using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiClose.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ServiClose.Data;

namespace ServiClose.Controllers
{
    /// <summary>
    /// Adminisitra las cuentas de usuario y roles.
    /// </summary>
    [ApiController]
    [Route("api/cuentas")]
    public class CuentasController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext context;

        public CuentasController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IConfiguration configuration,
            ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _configuration = configuration;
            this.context = context;
        }

        /// <summary>
        /// Crea un nuevo usuario y devuelve un token JWT si la creación es exitosa.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("Crear")]
        [AllowAnonymous]
        public async Task<ActionResult<UserToken>> CreateUser([FromBody] UserInfo model)
        {
            var registrationRole = await _roleManager.FindByNameAsync("UsuarioRegistrado");
            var registrationRoleName = registrationRole?.Name;
            if (string.IsNullOrWhiteSpace(registrationRoleName))
            {
                return Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    detail: "The 'UsuarioRegistrado' role is not configured in Identity.");
            }

            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, registrationRoleName);
                if (!roleResult.Succeeded)
                {
                    var cleanupResult = await _userManager.DeleteAsync(user);
                    if (!cleanupResult.Succeeded)
                    {
                        var roleErrors = string.Join(
                            "; ",
                            roleResult.Errors.Select(error => $"{error.Code}: {error.Description}"));
                        var cleanupErrors = string.Join(
                            "; ",
                            cleanupResult.Errors.Select(error => $"{error.Code}: {error.Description}"));
                        throw new InvalidOperationException(
                            $"Could not assign the registration role ({roleErrors}) or remove the new user ({cleanupErrors}).");
                    }

                    return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        detail: "Could not assign the registration role to the new user.");
                }

                return await ConstruirToken(model);
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }

        /// <summary>
        /// Inicia sesión con un usuario existente y devuelve un token JWT si las credenciales son válidas.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<ActionResult<UserToken>> Login([FromBody] UserInfo model)
        {
            var identityUser = await _userManager.FindByEmailAsync(model.Email);
            if (identityUser is null)
            {
                return BadRequest("Login inválido");
            }

            var resultado = await _signInManager.CheckPasswordSignInAsync(
                identityUser,
                model.Password,
                lockoutOnFailure: true);

            if (resultado.Succeeded)
            {
                return await ConstruirToken(model);
            }

            return resultado.IsLockedOut
                ? StatusCode(423, "Cuenta temporalmente bloqueada.")
                : BadRequest("Login inválido");
        }

        
        /// <summary>
        /// Renueva el token JWT para el usuario autenticado. Requiere que el usuario esté autenticado con un token válido.
        /// Devuelve un nuevo token JWT con una nueva fecha de expiración.
        /// </summary>
        /// <returns></returns>
        [HttpPost("RenovarToken")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<UserToken>> Renovar()
        {
            var userInfo = new UserInfo
            {
                Email = HttpContext.User.FindFirstValue(ClaimTypes.Email)
                    ?? HttpContext.User.Identity?.Name
                    ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(userInfo.Email))
            {
                return Unauthorized();
            }

            return await ConstruirToken(userInfo);
        }

        
        /// <summary>
        /// Construye un token JWT para el usuario autenticado. Incluye los claims del usuario y sus roles.
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private async Task<UserToken> ConstruirToken(UserInfo userInfo)
        {
            var identityUser = await _userManager.FindByEmailAsync(userInfo.Email);
            if (identityUser is null)
            {
                throw new InvalidOperationException("The authenticated user no longer exists.");
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, userInfo.Email),
                new Claim(ClaimTypes.Email, userInfo.Email),
                new Claim(ClaimTypes.NameIdentifier, identityUser.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var claimsDB = await _userManager.GetClaimsAsync(identityUser);
            claims.AddRange(claimsDB);

            var roles = await _userManager.GetRolesAsync(identityUser);
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var jwtKey = _configuration["Jwt:Key"];
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey) ||
                string.IsNullOrWhiteSpace(jwtIssuer) ||
                string.IsNullOrWhiteSpace(jwtAudience))
            {
                throw new InvalidOperationException("JWT configuration is incomplete.");
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expirationMinutes = int.TryParse(
                _configuration["Jwt:ExpirationMinutes"],
                out var configuredMinutes)
                    ? configuredMinutes
                    : 60;

            if (expirationMinutes is < 5 or > 1440)
            {
                throw new InvalidOperationException(
                    "Configuration value 'Jwt:ExpirationMinutes' must be between 5 and 1440.");
            }

            var expiracion = DateTime.UtcNow.AddMinutes(expirationMinutes);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiracion,
                signingCredentials: creds);

            return new UserToken()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiracion = expiracion
            };

        }

        
        /// <summary>
        /// Obtiene la lista de usuarios registrados en el sistema.
        /// Requiere que el usuario esté autenticado con un token válido y tenga el rol "Admin".
        /// </summary>
        /// <returns></returns>
        [HttpGet("Usuarios")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult<List<UsuarioDTO>>> Get()
        {
            var queryable = context.Users.AsQueryable();
            queryable = queryable.OrderBy(x => x.Email);
            return await queryable.Select(x => new UsuarioDTO
            {
                Id = x.Id,
                Email = x.Email ?? string.Empty
            }).ToListAsync();
        }

        /// <summary>
        /// Obtiene los detalles de un usuario específico por su ID.
        /// Requiere que el usuario esté autenticado con un token válido y tenga el rol "Admin".
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Usuarios/{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult<UsuarioDetalleDto>> GetUsuarioDetalle(string id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            var dto = new UsuarioDetalleDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                Rol = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty
            };
            return dto;
        }

        /// <summary>
        /// Obtiene la lista de roles registrados en el sistema.
        /// </summary>
        /// <returns></returns>
        [HttpGet("Roles")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult<List<string>>> GetRoles()
        {
            var roles = await context.Roles
                .Where(x => x.Name != null)
                .Select(x => x.Name!)
                .ToListAsync();
            return roles;
        }

        /// <summary>
        /// Crea un rol nuevo. Requiere autenticación JWT y el rol "Admin".
        /// </summary>
        /// <param name="crearRolDTO">Nombre del rol que se creará.</param>
        /// <returns>El nombre del rol creado.</returns>
        [HttpPost("Roles")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult> CrearRol([FromBody] CrearRolDTO crearRolDTO)
        {
            if (await _roleManager.RoleExistsAsync(crearRolDTO.NombreRol))
            {
                return Conflict($"El rol '{crearRolDTO.NombreRol}' ya existe.");
            }

            var role = new IdentityRole(crearRolDTO.NombreRol);
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(error => error.Code == "DuplicateRoleName"))
                {
                    return Conflict(result.Errors);
                }

                return BadRequest(result.Errors);
            }

            return StatusCode(StatusCodes.Status201Created, new { crearRolDTO.NombreRol });
        }

        
        /// <summary>
        /// Asigna un rol a un usuario existente. Requiere que el usuario esté autenticado con un token válido y tenga el rol "Admin".
        /// </summary>
        /// <param name="editarRolDTO"></param>
        /// <returns></returns>
        [HttpPost("AsignarRol")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult> AsignarRol(EditarRolDTO editarRolDTO)
        {
            var user = await _userManager.FindByIdAsync(editarRolDTO.UsuarioId);
            if (user == null)
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, editarRolDTO.NombreRol))
            {
                var roleExists = await context.Roles
                    .AnyAsync(x => x.Name == editarRolDTO.NombreRol);
                if (!roleExists)
                {
                    return BadRequest($"Role '{editarRolDTO.NombreRol}' does not exist.");
                }

                var result = await _userManager.AddToRoleAsync(user, editarRolDTO.NombreRol);
                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }
            }

            return NoContent();
        }
        
        /// <summary>
        /// Remueve un rol de un usuario existente. Requiere que el usuario esté autenticado con un token válido y tenga el rol "Admin".
        /// </summary>
        /// <param name="editarRolDTO"></param>
        /// <returns></returns>
        [HttpPost("RemoveRol")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        public async Task<ActionResult> RemoverRol(EditarRolDTO editarRolDTO)
        {
            var user = await _userManager.FindByIdAsync(editarRolDTO.UsuarioId);
            if (user == null)
            {
                return NotFound();
            }

            if (await _userManager.IsInRoleAsync(user, editarRolDTO.NombreRol))
            {
                var result = await _userManager.RemoveFromRoleAsync(user, editarRolDTO.NombreRol);
                if (!result.Succeeded)
                {
                    return BadRequest(result.Errors);
                }
            }

            return NoContent();
        }

    }
}
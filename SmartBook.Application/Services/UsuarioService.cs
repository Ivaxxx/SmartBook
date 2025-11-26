using AutoMapper;
using SmartBook.Application.DTOs.Usuarios;
using SmartBook.Application.Interfaces.Services;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public UsuarioService(IUnitOfWork unit, IMapper mapper, IEmailService emailService)
        {
            _unit = unit;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<IEnumerable<UsuarioResponseDTO>> GetAllAsync()
        {
            var usuarios = await _unit.Usuarios.GetAllAsync();
            return _mapper.Map<IEnumerable<UsuarioResponseDTO>>(usuarios);
        }

        public async Task<UsuarioResponseDTO?> GetByIdAsync(int id)
        {
            var user = await _unit.Usuarios.GetByIdAsync(id);
            if (user == null)
                return null;

            return _mapper.Map<UsuarioResponseDTO>(user);
        }

        public async Task<UsuarioResponseDTO> CreateAsync(UsuarioCreateDTO dto)
        {
            var exists = await _unit.Usuarios.ExistsAsync(u =>
                u.Identificacion == dto.Identificacion ||
                u.CorreoInstitucional == dto.CorreoInstitucional
            );

            if (exists)
                throw new InvalidOperationException("El usuario ya existe");

            var entity = _mapper.Map<Usuario>(dto);

            await _unit.Usuarios.AddAsync(entity);
            await _unit.SaveAsync();

            return _mapper.Map<UsuarioResponseDTO>(entity);
        }

        public async Task<bool> UpdateAsync(int id, UsuarioUpdateDTO dto)
        {
            var user = await _unit.Usuarios.GetByIdAsync(id);
            if (user == null)
                return false;

            _mapper.Map(dto, user);

            _unit.Usuarios.Update(user);
            await _unit.SaveAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _unit.Usuarios.GetByIdAsync(id);
            if (user == null)
                return false;

            _unit.Usuarios.Delete(user);
            await _unit.SaveAsync();

            return true;
        }

        public async Task<bool> VerificarCuentaAsync(string token, string email)
        {
            var usuario = (await _unit.Usuarios
                .FindAsync(x => x.TokenVerificacion == token && x.CorreoInstitucional == email))
                .FirstOrDefault();

            if (usuario == null || usuario.TokenExpiracion < DateTime.UtcNow)
                return false;

            usuario.CuentaConfirmada = true;
            usuario.TokenVerificacion = null;
            usuario.TokenExpiracion = null;

            _unit.Usuarios.Update(usuario);
            await _unit.SaveAsync();

            await _emailService.SendAsync(
                usuario.CorreoInstitucional,
                "Cuenta verificada",
                "Tu cuenta ha sido activada."
            );

            return true;
        }
    }
}

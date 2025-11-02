

using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Interface;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();
            return users.Select(u => new UserDto(u.Id!, u.Name, u.Email, u.CreatedAt));
        }

        public async Task<UserDto?> GetByIdAsync(string id)
        {
            var u = await _repo.GetByIdAsync(id);
            return u is null ? null : new UserDto(u.Id!, u.Name, u.Email, u.CreatedAt);
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            var user = new User { Name = dto.Name, Email = dto.Email };
            await _repo.CreateAsync(user);
            return new UserDto(user.Id!, user.Name, user.Email, user.CreatedAt);
        }

        public async Task UpdateAsync(string id, UpdateUserDto dto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user is null) throw new Exception("User not found");
            user.Name = dto.Name;
            user.Email = dto.Email;
            await _repo.UpdateAsync(user);
        }

        public async Task DeleteAsync(string id)
        {
            await _repo.DeleteAsync(id);
        }
    }
}

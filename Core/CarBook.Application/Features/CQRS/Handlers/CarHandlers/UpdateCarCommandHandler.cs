using CarBook.Application.Features.CQRS.Commands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.CarHandlers
{
    public class UpdateCarCommandHandler
    {
        private readonly IRepository<Car> _repository;
        public UpdateCarCommandHandler(IRepository<Car> repository)
        {
            _repository = repository;
        }

        public async Task Handle(UpdateCarCommand command)
        {
            var entity = await _repository.GetByIdAsync(command.CarId);
            entity.BrandId = command.BrandId;
            entity.Model = command.Model;
            entity.CoverImageUrl = command.CoverImageUrl;
            entity.Km = command.Km;
            entity.Transmission = command.Transmission;
            entity.Seats = command.Seats;
            entity.Luggage = command.Luggage;
            entity.Fuel = command.Fuel;
            entity.BigImageUrl = command.BigImageUrl;
            await _repository.UpdateAsync(entity);
        }
    }
}

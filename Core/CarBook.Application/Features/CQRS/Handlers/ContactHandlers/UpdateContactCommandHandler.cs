using CarBook.Application.Features.CQRS.Commands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.ContactHandlers
{
    public class UpdateContactCommandHandler
    {
        private readonly IRepository<Contact> _repository;
        public UpdateContactCommandHandler(IRepository<Contact> repository)
        {
            _repository = repository;
        }

        public async Task Handle(UpdateContactCommand command)
        {
            var entity = await _repository.GetByIdAsync(command.ContactId);
            entity.Name = command.Name;
            entity.Email = command.Email;
            entity.Subject = command.Subject;
            entity.Message = command.Message;
            entity.SendDate = command.SendDate;
            await _repository.UpdateAsync(entity);
        }
    }
}

using CarBook.Application.Features.Mediator.Commands.BlogCommands;
using CarBook.Application.Interfaces;
using CarBook.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.Mediator.Handlers.BlogHandlers
{
    public class UpdateBlogCommandHandler : IRequestHandler<UpdateBlogCommand>
    {
        private readonly IRepository<Blog> _repository;

        public UpdateBlogCommandHandler(IRepository<Blog> repository)
        {
            _repository = repository;
        }

        public async Task Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.BlogId);
            entity.Title = request.Title;
            entity.AuthorId = request.AuthorId;
            entity.CoverImageUrl = request.CoverImageUrl;
            entity.CreatedDate = request.CreatedDate;
            entity.Description = request.Description;
            entity.CategoryId = request.CategoryId;
            await _repository.UpdateAsync(entity);
        }
    }
}

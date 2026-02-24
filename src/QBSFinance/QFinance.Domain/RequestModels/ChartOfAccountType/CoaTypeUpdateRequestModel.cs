using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.ChartOfAccountType
{
    public class CoaTypeUpdateRequestModel
    {        
        public long Id { get; set; }
        
        public string Title { get; set; }
        
        public string ItemType { get; set; }
        
        public string DefaultBalance { get; set; }
        
        public string Code { get; set; }

        public long? CompanyId { get; set; }
        
        public long? BranchId { get; set; }

    }

    public class CoaTypeUpdateRequestValidator : AbstractValidator<CoaTypeUpdateRequestModel>
    {
        public CoaTypeUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid chart of account type Id.");
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(200)
                .WithMessage("Title cannot exceed 200 characters.");
            RuleFor(x => x.ItemType)
                .NotEmpty()
                .WithMessage("Item type is required.")
                .MaximumLength(100)
                .WithMessage("Item type cannot exceed 100 characters.");
            RuleFor(x => x.DefaultBalance)
                .NotEmpty()
                .WithMessage("Default balance is required.")
                .MaximumLength(50)
                .WithMessage("Default balance cannot exceed 50 characters.");
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Code is required.")
                .MaximumLength(50)
                .WithMessage("Code cannot exceed 50 characters.");
            RuleFor(x => x.CompanyId)
                .NotNull()
                .WithMessage("Company is required.")
                .GreaterThan(0)
                .WithMessage("Valid company is required.");

            RuleFor(x => x.BranchId)
                .NotNull()
                .WithMessage("Branch is required.")
                .GreaterThan(0)
                .WithMessage("Valid branch is required.");
        }
    }
}

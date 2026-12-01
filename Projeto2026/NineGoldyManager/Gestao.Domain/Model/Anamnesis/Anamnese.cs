using FluentValidation;
using Gestao.Domain.Interfaces;
using Gestao.Domain.Model.Anamnesis;
using Gestao.Domain.Model.Customers;

namespace Gestao.Domain.Model.Sessions
{
    public class Anamnese: IStatusManager
    {
        public Guid Id { get; set; }        
        public Guid? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public AnamnesisModelTypeEnum Type {get;set;} = AnamnesisModelTypeEnum.MedicalSpa;
        public ICollection<AnamineseFields>? FieldsJson { get; set; }
        public string? Signature { get; set; } //conteudo da imagem

        public StatusEnum Status { get; set; } = StatusEnum.Normal;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
        public DateTimeOffset? UpdatedAt { get; set; }   
        public DateTimeOffset? DeletedAt { get; set; }   
    }

    public class AnamneseValidator : AbstractValidator<Anamnese>
    {
        public AnamneseValidator()
        {
            RuleFor(i => i.CustomerId)
                .NotEmpty().WithMessage("Nenhum cliente informado");
        }
    }

    public class AnamineseFields
    {
        public string? FieldName { get; set; }
        public string? FieldType { get; set; }
        public string? FieldLabel { get; set; }
        public string? FieldValue { get; set; }
    }

    public enum AnamneseFieldTypeEnum
    {
        Text = 1,
        TextArea = 2,
        Select = 3,
        Radio = 4,
        Checkbox = 5
    }    
}
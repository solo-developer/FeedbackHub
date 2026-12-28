using FeedbackHub.Domain.Exceptions;
using FeedbackHub.Domain.Helpers;

namespace FeedbackHub.Domain.Entities
{
    public class FeedbackType : BaseEntity
    {
        protected FeedbackType()
        {
            
        }
        public FeedbackType(string type, string color, string? descriptionTemplate = null)
        {
            Update(type, color, descriptionTemplate);
        }

        public void Update(string type, string color, string? descriptionTemplate)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new InvalidValueException("Enter a name for the feedback type.");
            if (type.Trim().Length > MaxTypeLength) throw new InvalidValueException($"The name can have at most {MaxTypeLength} characters.");

            this.Type = type.Trim();
            this.Color = color;
            // An editor leaves some HTML behind when its text is deleted.
            this.DescriptionTemplate = HtmlText.ToPlainText(descriptionTemplate) == "" ? null : descriptionTemplate;
        }

        public const int MaxTypeLength = 100;
        public string @Type { get;private set; }
        public string Color { get;private set; }
        /// <summary>What a new ticket of this type starts with, as HTML. Asks for what the team needs to know.</summary>
        public string? DescriptionTemplate { get; private set; }

        public bool IsDeleted { get;private set; }

        public void MarkDeleted()
        {
            this.IsDeleted= true;
        }
        public void UndoDelete()
        {
            this.IsDeleted= false;  
        }
    }
}

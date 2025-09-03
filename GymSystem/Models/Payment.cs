using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.Models
{
    public enum PaymentMethod
    {
        Cash,
        Card,
        Online
    }
    public class Payment
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
        [Required(ErrorMessage = "Please select a customer with an active subscription.")]
        public int CustomerId { get; set; }

        [ValidateNever]
        [BindNever]
        public Customer Customer { get; set; }

        [Required]
        public PaymentMethod Method { get; set; }  
    }
}

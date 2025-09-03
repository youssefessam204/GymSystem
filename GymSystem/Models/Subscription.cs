using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;

namespace GymSystem.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Customer is required")]
        public int CustomerId { get; set; }

        [ValidateNever]
        [BindNever]
        public Customer Customer { get; set; } 

        [Required(ErrorMessage = "Subscription Type is required")]
        public int SubscriptionTypeId { get; set; }

        [ValidateNever]
        [BindNever]
        public SubscriptionType SubscriptionType { get; set; }  
    }
}

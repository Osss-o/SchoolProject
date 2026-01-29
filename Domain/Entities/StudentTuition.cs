using Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class StudentTuition
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public NationalFeeEnum? NationalFee { get; set; }
        public InternationalFeeEnum? InternationalFee { get; set; }
        public int BasePrice { get; set; }
        public DiscountEnum Discount { get; set; }
        public int FinalPrice { get; set; }
        public int PaidAmount { get; set; }
        public ICollection<Payment> Payments { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Data.Entities
{
    public abstract class Account
    {
        public int Id { get; set; }
        public byte[]? ProfileImage { get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public BirthDate UserBirthDate { get; set; } = null!;

        public LoginCreds LoginCreds { get; set; } = null!;

        public Address? UserAddress { get; set; }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Account Id: {Id}");
            sb.AppendLine($"Name: {FirstName} {LastName}");
            sb.AppendLine($"Email: {Email}");
            sb.AppendLine($"Phone: {Phone}");
            sb.AppendLine($"Birth Date: {UserBirthDate}");
            sb.AppendLine($"Address: {UserAddress}");
            sb.AppendLine($"Login Creds: {LoginCreds}");
            return sb.ToString();
        }
    }

    public class Customer : Account
    {
        public bool IsVip { get; set; }
        public DateTime? VipSince { get; set; }

        // overriding navigation properties to make them more specific
        public virtual ICollection<Cart>? Carts { get; set; } = new HashSet<Cart>();
        public virtual ICollection<PaymentMethod>? PaymentMethods { get; set; } = new HashSet<PaymentMethod>();
        public virtual ICollection<Order>? Orders { get; set; } = new HashSet<Order>();
        public virtual ICollection<ProductReview>? ProductReviews { get; set; } = new HashSet<ProductReview>();

        public override string ToString()
        {
            var sb = new StringBuilder(base.ToString());
            sb.AppendLine("Payment Methods:");
            foreach (var pm in PaymentMethods!)
            {
                sb.AppendLine($"  - {pm}");
            }

            sb.AppendLine("Orders:");
            foreach (var order in Orders!)
            {
                sb.AppendLine($"  - {order}");
            }

            sb.AppendLine($"Is VIP: {IsVip}");
            sb.AppendLine($"VIP Since: {VipSince}");
            sb.AppendLine($"Product Reviews Count: {ProductReviews?.Count}");

            return sb.ToString();
        }
    }


    public class Admin : Account
    {

    }
}
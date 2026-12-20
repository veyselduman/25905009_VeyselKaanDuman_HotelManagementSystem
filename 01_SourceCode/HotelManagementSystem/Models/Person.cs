using HotelManagementSystem.Helpers;
using HotelManagementSystem.Interfaces;

namespace HotelManagementSystem.Models
{
    /// <summary>
    /// Soyut temel kişi sınıfı (Soyutlama, Kapsülleme, Kalıtım, Çok Biçimlilik).
    /// Ad ve soyad alanları yalnızca harf içerebilir; sayı ve noktalama işareti engellenir.
    /// </summary>
    public abstract class Person : IEntity
    {
        private int _id;
        private string _firstName;
        private string _lastName;
        private string _phone;
        private string _email;
        private string _identityNo;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (!ValidationHelper.IsValidPersonName(value))
                    throw new BusinessRuleException("Ad alanı yalnızca harflerden oluşmalıdır (sayı ve noktalama işareti girilemez).");
                _firstName = value.Trim();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (!ValidationHelper.IsValidPersonName(value))
                    throw new BusinessRuleException("Soyad alanı yalnızca harflerden oluşmalıdır (sayı ve noktalama işareti girilemez).");
                _lastName = value.Trim();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (!ValidationHelper.IsValidPhone(value))
                    throw new BusinessRuleException("Geçerli bir telefon numarası giriniz (en az 10 rakam).");
                _phone = value.Trim();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (!ValidationHelper.IsValidEmail(value))
                    throw new BusinessRuleException("Geçerli bir e-posta adresi giriniz.");
                _email = value.Trim();
            }
        }

        public string IdentityNo
        {
            get => _identityNo;
            set
            {
                if (!ValidationHelper.IsValidIdentityOrPassport(value))
                    throw new BusinessRuleException("TC Kimlik / Pasaport No en az 6 karakter olmalı ve noktalama işareti içermemelidir.");
                _identityNo = value.Trim().ToUpperInvariant();
            }
        }

        public string FullName => $"{FirstName} {LastName}";

        protected Person(string firstName, string lastName, string phone, string email, string identityNo)
        {
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Email = email;
            IdentityNo = identityNo;
        }

        public abstract string GetProfileSummary();
        public virtual decimal GetDiscountRate() => 0m;
    }
}

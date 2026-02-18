using System.ComponentModel.DataAnnotations;

namespace AspNetPractice11.Attributes
{
    public class PersonNameAttribute : ValidationAttribute
    {
        //массив для хранения допустимых имен
        string[] _names;


        public PersonNameAttribute(string[] names)
        {
            _names = names;
        }
        public override bool IsValid(object? value)
        {
            if (value is string name)
            {
                return _names.Contains(name);
            }


            return false;
        }
    }
}

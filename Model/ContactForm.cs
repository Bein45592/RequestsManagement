namespace ContactFormApi.Model
{
    public class BaseContactForm
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public List<string> Departments { get; set; }
        public string Message { get; set; }
    }
    public class ContactForm : BaseContactForm
    {
        public int Id { get; set; }
    }
}

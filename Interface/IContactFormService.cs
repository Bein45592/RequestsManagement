using ContactFormApi.Model;

namespace ContactFormApi.Interface
{
    public interface IContactFormService
    {
        List<ContactForm> GetAll();
        ContactForm Get(int id);
        ContactForm Create(BaseContactForm form);
        void Update(int id, ContactForm form);
        void Delete(int id);
    }
}

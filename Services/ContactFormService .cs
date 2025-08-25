using System.Text.Json;
using ContactFormApi.Interface;
using ContactFormApi.Model;

namespace ContactFormApi.Services
{
    public class ContactFormService: IContactFormService
    {
        private readonly string _path = "Data/contact_forms.json";

        // רשימת הפניות בזיכרון
        private List<ContactForm> _forms = new();

        // מזהה הבא לפנייה חדשה
        private int _nextId = 1;

        /// אתחול השירות: קריאה מהקובץ והגדרת מזהה הבא.
        public ContactFormService()
        {
            LoadData();
        }

        /// טוען את הנתונים מהקובץ JSON ומחשב את המזהה הבא.
        private void LoadData()
        {
            if (File.Exists(_path))
            {
                var json = File.ReadAllText(_path);
                _forms = JsonSerializer.Deserialize<List<ContactForm>>(json) ?? new List<ContactForm>();
                _nextId = _forms.Any() ? _forms.Max(f => f.Id) + 1 : 1;
            }
        }

        /// שומר את הנתונים לקובץ JSON.
        private void SaveData()
        {
            var json = JsonSerializer.Serialize(_forms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }

        /// מחזיר את כל הפניות.
        public List<ContactForm> GetAll() => _forms;

        /// מחזיר פנייה לפי מזהה.
        public ContactForm Get(int id) => _forms.FirstOrDefault(f => f.Id == id);

        /// יוצר פנייה חדשה ומוסיף אותה לרשימה ולקובץ.
        public ContactForm Create(BaseContactForm oReq)
        {
            var form = new ContactForm
            {
                Id = _nextId++,
                Name = oReq.Name,
                Phone = oReq.Phone,
                Email = oReq.Email,
                Departments = oReq.Departments,
                Message = oReq.Message
            };

            _forms.Add(form);
            SaveData();
            return form;
        }
        /// מעדכן פנייה קיימת לפי מזהה.
        public void Update(int id, ContactForm form)
        {
            var index = _forms.FindIndex(f => f.Id == id);
            if (index != -1)
            {
                form.Id = id;
                _forms[index] = form;
                SaveData();
            }
        }

        /// מוחק פנייה לפי מזהה.
        public void Delete(int id)
        {
            _forms = _forms.Where(f => f.Id != id).ToList();
            SaveData();
        }
    }
}
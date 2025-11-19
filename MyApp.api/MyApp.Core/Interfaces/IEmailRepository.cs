using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public interface IEmailRepository
    {
        Task<EmailMessage?> GetByIdAsync(Guid id);
        Task<List<EmailMessage>> SearchAsync(
            string? sender,
            string? receiver,
            string? content,
            string? attachmentName,
            string? attributeKey,
            string? attributeValue,
            int page,
            int pageSize);

        Task AddAsync(EmailMessage email);
        Task ArchiveAsync(Guid emailId);

    Task<List<EmailArchive>> GeAllArchiveDetailsAsync();

      Task<EmailArchive?> GetArchiveByIdAsync(Guid id);
        Task<List<EmailTemplate>> GetAllEmailTemplateAsync();

        Task<EmailAttribute?> GetEmailAttributesByIdAsync(Guid id);
        Task<List<EmailAttribute>> GetAllEmailAttributesAsync();
        Task<List<Attachment>> GetAllEmailAttachmentsAsync();

        Task<List<EmailTemplateVersion>> GetAllEmailVersionsAsync();
        Task<EmailTemplateVersion?> GetEmailTemplateVersionsAsync(Guid id);
       Task<EmailTemplate?> GetEmailTemplateByIdAsync(Guid id);
        Task AddAttributeAsync(EmailAttribute email);

       
        Task AddTemplateAsync(EmailTemplate email);
        Task<Attachment?> GetEmailAttachmentesByIdAsync(Guid id);
        Task UpdateAsync(EmailMessage message);
    }
 




}

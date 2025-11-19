using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class EmailRepository : IEmailRepository
    {
        private readonly AppDbContext _context;

        public EmailRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmailMessage?> GetByIdAsync(Guid id)
        {
            return await _context.EmailMessages
                .Include(e => e.Attachments)
                .Include(e => e.Attributes)
                .Include(e => e.ReadReceipts)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmailArchive?> GetEmailArchiveByIdAsync(Guid id)
        {
            return await _context.EmailArchives
                .Include(e => e.EmailMessage)
                .Include(e => e.EmailMessage.Attributes)
                .Include(e => e.EmailMessage.ReadReceipts)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<EmailMessage>> SearchAsync(string? sender, string? receiver, string? content, string? attachmentName,
           string? attributeKey, string? attributeValue,int page, int pageSize)
        {
            var query = _context.EmailMessages.Include(e => e.Attachments).Include(e => e.Attributes).Include(e => e.ReadReceipts)
                  .Include(e => e.Template).Include(e => e.Template.Versions).AsQueryable();

            if (!string.IsNullOrEmpty(sender))
                query = query.Where(e => e.From.Contains(sender));

            if (!string.IsNullOrEmpty(receiver))
                query = query.Where(e => e.To.Contains(receiver));

            if (!string.IsNullOrEmpty(content))
                query = query.Where(e => e.Content.Contains(content));

            if (!string.IsNullOrEmpty(attachmentName))
                query = query.Where(e => e.Attachments.Any(a => a.FileName.Contains(attachmentName)));

            if (!string.IsNullOrEmpty(attributeKey) && !string.IsNullOrEmpty(attributeValue))
                query = query.Where(e => e.Attributes.Any(a => a.Key == attributeKey && a.Value.Contains(attributeValue)));

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task AddAsync(EmailMessage email)
        {
            _context.EmailMessages.Add(email);
            await _context.SaveChangesAsync();
        }

        public async Task ArchiveAsync(Guid emailId)
        {
            // Step 1: Add to archive
            var archive = new EmailArchive
            {
                Id = Guid.NewGuid(),
                EmailMessageId = emailId,
                ArchivedAt = DateTime.UtcNow
            };

            _context.EmailArchives.Add(archive);

         

            await _context.SaveChangesAsync();

        }


        public async Task<EmailArchive?> GetArchiveByIdAsync(Guid id)
        {
            return await _context.EmailArchives.Include(e => e.EmailMessage)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmailTemplate?> GetEmailTemplateByIdAsync(Guid id)
        {
            return await _context.EmailTemplates.Include(e => e.Versions)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<List<EmailArchive>> GeAllArchiveDetailsAsync()
        {
            return await _context.EmailArchives
                .Include(e => e.EmailMessage)
                .Include(e => e.EmailMessage.Attributes)
                .Include(e => e.EmailMessage.Attachments)
                .Include(e => e.EmailMessage.ReadReceipts)
                 .Include(e => e.EmailMessage.Template)
                 .Include(e => e.EmailMessage.Template.Versions)
                .ToListAsync();
        }
        public async Task<List<EmailTemplate>> GetAllEmailTemplateAsync()
        {
            return await _context.EmailTemplates.Include(e => e.Versions).ToListAsync();
        }

        public async Task<EmailTemplateVersion?> GetEmailTemplateVersionsAsync(Guid id)
        {
            return await _context.EmailTemplateVersions
                .FirstOrDefaultAsync(e => e.Id == id);
        }
        public async Task<List<EmailTemplateVersion>> GetAllEmailVersionsAsync()
        {
            return await _context.EmailTemplateVersions.ToListAsync();
        }

        public async Task<EmailAttribute?> GetEmailAttributesByIdAsync(Guid id)
        {
            return await _context.EmailAttributes
                .FirstOrDefaultAsync(e => e.Id == id);
        }


        public async Task<List<EmailAttribute>> GetAllEmailAttributesAsync()
        {
            return await _context.EmailAttributes.ToListAsync();
          
        }

        public async Task<List<Attachment>> GetAllEmailAttachmentsAsync()
        {
            return await _context.Attachments.ToListAsync();

        }

        public async Task<Attachment?> GetEmailAttachmentesByIdAsync(Guid id)
        {
            return await _context.Attachments
                .FirstOrDefaultAsync(e => e.Id == id);
        }




        public async Task AddTemplateAsync(EmailTemplate email)
        {
            _context.EmailTemplates.Add(email);
            await _context.SaveChangesAsync();
        }

        public Task AddAttributeAsync(EmailAttribute email)
        {
            throw new NotImplementedException();


        }

        public async Task UpdateAsync(EmailMessage message)
        {
            _context.EmailMessages.Update(message);
            await _context.SaveChangesAsync();
        }

    }
}

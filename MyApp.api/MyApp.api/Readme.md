# 📧 Email Communication System

A robust and extensible system for managing email templates, messages, attachments, attributes, read receipts, and archiving — built with ASP.NET Core and Entity Framework Core.

---

## 🚀 Features

- Create and version reusable email templates
- Compose and send rich email messages
- Attach files and dynamic attributes to emails
- Track read receipts per recipient
- Archive emails for long-term storage
- Search and filter emails by sender, content, attributes, and more

---

## 🧱 Database Structure

### Entities

| Entity               | Description                                      |
|----------------------|--------------------------------------------------|
| `EmailTemplate`      | Defines reusable email formats                   |
| `EmailTemplateVersion` | Tracks changes to templates over time         |
| `EmailMessage`       | Represents a sent email                          |
| `EmailAttribute`     | Key-value metadata for emails                    |
| `Attachment`         | Binary file attachments                          |
| `EmailReadReceipt`   | Tracks when recipients read the email            |
| `EmailArchive`       | Stores archived email references                 |

### Relationships

- `EmailTemplate` → `EmailTemplateVersion` (1:N)
- `EmailTemplate` → `EmailMessage` (1:N, optional)
- `EmailMessage` → `EmailAttribute`, `Attachment`, `EmailReadReceipt`, `EmailArchive` (1:N)

---


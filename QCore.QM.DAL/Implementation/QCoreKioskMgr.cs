using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using NodaTime;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.Common.QM.Options;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Net;
using System.Text.RegularExpressions;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreKioskMgr : IQCoreKioskMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreKioskMgr> _logger;
        private readonly IQCoreServiceMgr _serviceMgr;
        private readonly IQCoreQueueMgr _queueMgr;
        private readonly MediaOptions _media;


        public QCoreKioskMgr(QCoreContext context, ILogger<QCoreKioskMgr> logger, IQCoreServiceMgr serviceMgr, IOptions<MediaOptions> mediaOptions, IQCoreQueueMgr queueMgr)
        {
            _context = context;
            _logger = logger;
            _serviceMgr = serviceMgr;
            _queueMgr = queueMgr;
            _media = mediaOptions.Value;

        }

        public async Task<Kiosk> GetAsync(Guid guid)
        {
            var kiosk = await RetrieveKioskAsync(guid);

            return kiosk;
        }

        public async Task<Kiosk> GetAsync(int id)
        {
            var kiosk = await RetrieveKioskAsync(id);

            return kiosk;
        }
        public async Task<Kiosk> GetKioskViaCode(string code)
        {
            var kiosk = await _context.Kiosks
                                        .Include(k => k.Services.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Queues)
                                        .Where(k => k.Code != null && k.Code != "" && !k.IsDeleted)
                                        .SingleOrDefaultAsync(k => k.Code == code);

            if (kiosk == null)
            {
                var errorMsg = $"Unable to find Kiosk with code of {code} ";
                throw new ArgumentException(errorMsg, nameof(code));
            }

            return kiosk;
        }

        public async Task<Kiosk> GetEKioskViaCode(string code)
        {
            var kiosk = await _context.Kiosks
                                        .Include(k => k.Services.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Queues)
                                        .Where(k => k.IsEKiosk && k.Code != null && k.Code != "" && !k.IsDeleted)
                                        .SingleOrDefaultAsync(k => k.Code == code);

            if (kiosk == null)
            {
                var errorMsg = $"Unable to find eKiosk with code of {code} ";
                throw new ArgumentException(errorMsg, nameof(code));
            }

            return kiosk;
        }

        public async Task<List<Kiosk>> GetListAsync()
        {
            return await _context.Kiosks
                                    .Include(k => k.Services.Where(s => !s.IsDeleted))
                                        .ThenInclude(s => s.Queues)
                                    .Include(m => m.Medias)
                                    .Where(k => !k.IsDeleted)
                                    .ToListAsync();
        }

        public virtual async Task<Kiosk> CreateAsync(QCoreKioskCreateDto data)
        {
            var servicePointList = await RetrieveMappedServices(data.MappedServicesGuidList);

            var newKiosk = new Kiosk
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                Services = servicePointList,
                IsEKiosk = data.IsEKiosk,
                Code = data.Code?.Trim(),
                IpAddress = data.IpAddress?.Trim(),
                ShouldVerifyViaIpAddress = data.ShouldVerifyViaIpAddress,
            };
            await ValidateKioskBeforeUpdateInsert(newKiosk);

            var entity = await _context.Kiosks.AddAsync(newKiosk);
            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<Kiosk> EditAsync(QCoreKioskEditDto data)
        {
            var kiosk = await RetrieveKioskAsync(data.Guid, asTrackable: true);

            kiosk.Name = data.Name.Trim();
            kiosk.Services = await RetrieveMappedServices(data.MappedServicesGuidList);
            kiosk.ShouldVerifyViaIpAddress = data.ShouldVerifyViaIpAddress;
            kiosk.IpAddress = data.IpAddress?.Trim();
            kiosk.Code = data.Code?.Trim();
            kiosk.IsEKiosk = data.IsEKiosk;

            await ValidateKioskBeforeUpdateInsert(kiosk);

            var entity = _context.Kiosks.Update(kiosk);

            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var kiosk = await RetrieveKioskAsync(guid, asTrackable: true);

            kiosk.IsDeleted = true;

            _context.Kiosks.Update(kiosk);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public async Task<List<Service>> GetServiceListAsync(Guid guid)
        {
            var kiosk = await RetrieveKioskAsync(guid);

            return kiosk.Services.ToList();
        }

        public async Task<Queue?> CreateQueueAsync(Guid guid, Guid serviceGuid, string remarks)
        {
            var kiosk = await RetrieveKioskAsync(guid);
            var service = await _serviceMgr.GetAsync(serviceGuid);

            _logger.LogTrace($"Kiosk {kiosk.Name} is called to create a queue of service {service.Name}");

            if (!kiosk.Services.Any(s => s.Id == service.Id))
            {
                var errorMsg = $"Attempting to create a queue for service of {service.Name}({service.Guid}) which Kiosk {kiosk.Name}({kiosk.Guid}) is not mapped to!";
                throw new ArgumentException(errorMsg, nameof(serviceGuid));
            }

            var nextQueueNum = await _serviceMgr.GenerateNextQueueNumberAndSaveAsync(service);

            var queue = await _queueMgr.CreateQueueViaKioskAsync(service, nextQueueNum, remarks, kiosk);

            await _context.SaveChangesAsync();

            return await RetrieveQueueContentsFromContextAsync(queue);
        }


        protected virtual async Task<List<Service>> RetrieveMappedServices(List<Guid> mappedServicesGuidList)
        {
            List<Service> serviceList = await _context.Services
                                                        .AsTracking()
                                                        .Where(s => mappedServicesGuidList.Contains(s.Guid) & !s.IsDeleted).ToListAsync();

            if (serviceList.Count != mappedServicesGuidList.Count)
            {
                var differenceSet = mappedServicesGuidList.ExceptBy(serviceList.Select(sp => sp.Guid), (guid) => guid);

                throw new ArgumentException($"Unable to find mapped service points with GUIDs {{{String.Join(",", differenceSet)}}}");
            }

            return serviceList;
        }

        protected virtual async Task ValidateKioskBeforeUpdateInsert(Kiosk kiosk)
        {
            if (kiosk.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted kiosk of {kiosk.Guid}!";
                throw new ArgumentException(errorMsg, nameof(kiosk));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.Kiosks.AnyAsync(k => k.Name == kiosk.Name &&
                                                                                !k.IsDeleted &&
                                                                                k.Guid != kiosk.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for kiosk: {kiosk.Name}!";
                throw new ArgumentException(errorMsg, nameof(kiosk));
            }

            if (!kiosk.Code.IsNullOrEmpty())
            {
                //Try to find duplicate code in the system if not null/empty
                bool duplicateCodeFound = await _context.Kiosks.AnyAsync(k => k.Code == kiosk.Code &&
                                                                                    !k.IsDeleted &&
                                                                                    k.Guid != kiosk.Guid);
                if (duplicateCodeFound)
                {
                    var errorMsg = $"Duplicate code found in database for kiosk: {kiosk.Code}!";
                    throw new ArgumentException(errorMsg, nameof(kiosk));
                }
            }


            //Validate IP addresses if not null/empty 
            if (kiosk.ShouldVerifyViaIpAddress)
            {
                if (kiosk.IpAddress.IsNullOrEmpty())
                {
                    var errorMsg = $"Kiosk must contain an IP address for validation!";
                    throw new ArgumentException(errorMsg, nameof(kiosk));
                }

                IPAddress? output = null;
                if (!IPAddress.TryParse(kiosk.IpAddress, out output))
                {
                    var errorMsg = $"Failed to parse IP address: {kiosk.IpAddress}";
                    throw new ArgumentException(errorMsg, nameof(kiosk));
                }

                kiosk.IpAddress = kiosk.IpAddress?.Trim();
            }
            else
            {
                kiosk.IpAddress = null;
            }
        }

        protected virtual async Task<Kiosk> RetrieveKioskAsync(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveKioskHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Kiosk> RetrieveKioskAsync(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveKioskHelper(null, id, throwIfDeleted, asTrackable);
        }


        protected virtual async Task<Kiosk> RetrieveKioskHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Kiosks
                                        .Include(k => k.Services.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Queues)
                                        .Include(d => d.Medias.Where(m => !m.IsDeleted))
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var kiosk = await queryString.SingleOrDefaultAsync(s => s.Guid == guid ||
                                                                    s.Id == id);


            if (kiosk == null)
            {
                var errorMsg = $"Unable to find kiosk with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if (throwIfDeleted && kiosk.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted kiosk of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return kiosk;
        }

        public async Task<QCoreQueuePositionDto> GetQueuePositionAsync(string queueNumber)
        {
            // Find the queue by queueNumber
            var queue = await _context.Queues
                .Include(q => q.Service)
                .Include(q => q.Status)
                .FirstOrDefaultAsync(q => !q.IsArchived && q.QueueNumber == queueNumber);

            if (queue == null)
            {
                throw new ArgumentException($"Queue with number {queueNumber} not found");
            }

            // Count queues ahead of this queue (same service, waiting status, created before)
            var queuesAhead = await _context.Queues
                .CountAsync(q => !q.IsArchived &&
                                q.ServiceId == queue.ServiceId &&
                                q.StatusId == (int)QueueStatusEnum.Waiting &&
                                q.CreateTimeUTC < queue.CreateTimeUTC);

            var position = queue.StatusId == (int)QueueStatusEnum.Waiting
                ? queuesAhead + 1
                : 0;


            return new QCoreQueuePositionDto
            {
                QueueNumber = queue.QueueNumber,
                CurrentPosition = position,
                Status = queue.Status.Name,
                Service = new QCoreServiceCompactDto
                {
                    Guid = queue.Service.Guid,
                    Name = queue.Service.Name
                },
                RegisteredAt = queue.CreateTimeUTC.ToDateTimeUtc()
            };
        }

        public async Task<QCoreCurrentMediaDto> GetCurrentKioskMediaAsync(Guid kioskGuid)
        {
            var kiosk = await RetrieveKioskAsync(kioskGuid, asTrackable: true);

            if (kiosk == null)
                return new QCoreCurrentMediaDto { Success = false, IsVideo = false, IsImages = false };

            var hasVideo = kiosk.Medias.Any(m => m.MediaTypeId == (int)MediaTypeEnum.Video);
            var hasImages = kiosk.Medias.Any(m => m.MediaTypeId == (int)MediaTypeEnum.Image);

            List<QCoreMediaInfoDto> mediaList;

            if (hasVideo)
            {
                var video = kiosk.Medias.First(m => m.MediaTypeId == (int)MediaTypeEnum.Video);
                mediaList = new List<QCoreMediaInfoDto>
        {
            new QCoreMediaInfoDto
            {
                Guid           = video.Guid,
                Filename       = video.Filename,
                Size           = video.Filesize,
                UploadTime     = video.UploadTimestampUTC.ToString(),
                WebPath        = $"{_media.RequestPath}/{video.Filename}",
                FullUrl        = _media.GetMediaUrl(video.Filename),
                Priority       = video.Priority
            }
        };
            }
            else if (hasImages)
            {
                mediaList = kiosk.Medias
                    .Where(m => m.MediaTypeId == (int)MediaTypeEnum.Image)
                    .OrderBy(m => m.Priority)
                    .ThenByDescending(m => m.UploadTimestampUTC)
                    .Select(m => new QCoreMediaInfoDto
                    {
                        Guid = m.Guid,
                        Filename = m.Filename,
                        Size = m.Filesize,
                        UploadTime = m.UploadTimestampUTC.ToString(),
                        WebPath = $"{_media.RequestPath}/{m.Filename}",
                        FullUrl = _media.GetMediaUrl(m.Filename),
                        Priority = m.Priority
                    })
                    .ToList();
            }
            else
            {
                return new QCoreCurrentMediaDto { Success = true, IsVideo = false, IsImages = false };
            }

            return new QCoreCurrentMediaDto
            {
                Success = true,
                IsVideo = hasVideo,
                IsImages = hasImages,
                MediaList = mediaList
            };
        }


        public async Task AssignVideoAsync(Guid kioskGuid, Guid videoGuid)
        {
            var kiosk = await RetrieveKioskAsync(kioskGuid, asTrackable: true);

            var media = await _context.Medias.AsTracking().SingleOrDefaultAsync(m => m.Guid == videoGuid && m.MediaTypeId == (int)MediaTypeEnum.Video);
            if (media == null)
            {
                var errorMsg = $"Unable to find video with guid {videoGuid}!";
                throw new ArgumentException(errorMsg, nameof(videoGuid));
            }

            kiosk.Medias.Clear();
            kiosk.Medias.Add(media);

            _context.Kiosks.Update(kiosk);
            await _context.SaveChangesAsync();
        }

        public async Task AssignImagesAsync(Guid kioskGuid, List<Guid> imagesGuids)
        {
            var kiosk = await RetrieveKioskAsync(kioskGuid, asTrackable: true);
            var medias = await _context.Medias.AsTracking().Where(m => imagesGuids.Contains(m.Guid) && m.MediaTypeId == (int)MediaTypeEnum.Image).ToListAsync();
            if (medias.Count != imagesGuids.Count)
            {
                var differenceSet = imagesGuids.ExceptBy(medias.Select(m => m.Guid), (guid) => guid);
                var errorMsg = $"Unable to find images with guids {{{String.Join(",", differenceSet)}}}!";
                throw new ArgumentException(errorMsg, nameof(imagesGuids));
            }
            kiosk.Medias.Clear();
            foreach (var media in medias)
            {
                kiosk.Medias.Add(media);
            }
            _context.Kiosks.Update(kiosk);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ClearMediaAsync(Guid kioskGuid)
        {
            var kiosk = await RetrieveKioskAsync(kioskGuid, asTrackable: true);

            kiosk.Medias.Clear();

            _context.Kiosks.Update(kiosk);
            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<Guid> GetSecretKeyByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("Code cannot be null or empty", nameof(code));
            }

            var kiosk = await _context.Kiosks
                .Where(k => !k.IsDeleted && k.Code == code)
                .FirstOrDefaultAsync();

            if (kiosk == null)
            {
                var errorMsg = $"Unable to find kiosk with code: {code}";
                throw new ArgumentException(errorMsg, nameof(code));
            }

            // Convert string SecretKey to Guid
            if (Guid.TryParse(kiosk.SecretKey, out Guid secretKeyGuid))
            {
                return secretKeyGuid;
            }
            else
            {
                throw new InvalidOperationException($"SecretKey for kiosk with code {code} is not a valid GUID");
            }
        }

        protected virtual async Task<Queue> RetrieveQueueContentsFromContextAsync(Queue queue)
        {
            await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
            await _context.Entry(queue.Service).Collection(s => s.Queues).LoadAsync();
            await _context.Entry(queue).Reference(q => q.CurrentServicePoint).LoadAsync();

            return queue;
        }
    }
}

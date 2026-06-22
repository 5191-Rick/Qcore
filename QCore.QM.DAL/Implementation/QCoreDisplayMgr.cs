using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MimeKit.Text;
using QCore.QM.Clock.Interface;
using QCore.QM.Common;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using System.Text.RegularExpressions;
using QCore.QM.Common.QM.Options;
using Microsoft.Extensions.Options;
using QCore.QM.Common.QM.Helper;

namespace QCore.QM.DAL.Implementation
{
    public class QCoreDisplayMgr : IQCoreDisplayMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreDisplayMgr> _logger;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;
        private readonly MediaOptions _media;


        private readonly int _queueNumToRetrieve = 50;
        private readonly int _missedQueueNumToRetrieve = 30;


        public QCoreDisplayMgr(QCoreContext context, ILogger<QCoreDisplayMgr> logger,
            IQCoreServicePointMgr servicePointMgr, IOptions<MediaOptions> mediaOptions, IQCoreAuditMgr auditMgr, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _servicePointMgr = servicePointMgr;
            _auditMgr = auditMgr;
            _clock = clock;
            _media = mediaOptions.Value;
        }

        public async Task<Display> GetDisplayViaCode(string code)
        {
            var kiosk = await _context.Displays
                                        .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                                .ThenInclude(s => s.Queues)
                                        .Where(d => d.Code != null && d.Code != "" && !d.IsDeleted)
                                        .SingleOrDefaultAsync(k => k.Code == code);

            if (kiosk == null)
            {
                var errorMsg = $"Unable to find Display with code of {code} ";
                throw new ArgumentException(errorMsg, nameof(code));
            }

            return kiosk;
        }

        public async Task<Display> GetAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid);
            return display;
        }

        public async Task<Display> GetAsync(int id)
        {
            var display = await RetrieveDisplay(id);
            return display;
        }

        public async Task<List<Display>> GetListAsync()
        {
            return await _context.Displays
                                    .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                        .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                    .Include(m => m.Medias)
                                    .Where(d => !d.IsDeleted)
                                    .ToListAsync();
        }

        public virtual async Task<Display> CreateAsync(QCoreDisplayCreateDto data)
        {
            var servicePointList = await RetrieveMappedServicePoints(data.MappedServicePointsGuidList);

            var newDisplay = new Display
            {
                Name = data.Name.Trim(),
                IsDeleted = false,
                ServicePoints = servicePointList,
                Code = data.Code.Trim(),
                Marquee = data.Marquee.Trim()
            };
            await ValidateDisplayBeforeUpdateInsert(newDisplay);

            var entity = await _context.Displays.AddAsync(newDisplay);


            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<Display> EditAsync(QCoreDisplayEditDto data)
        {
            var display = await RetrieveDisplay(data.Guid, asTrackable: true);

            display.Name = data.Name.Trim();
            display.Code = data.Code.Trim();
            display.Marquee = data.Marquee.Trim();

            display.ServicePoints = await RetrieveMappedServicePoints(data.MappedServicePointsGuidList);

            await ValidateDisplayBeforeUpdateInsert(display);

            var entity = _context.Displays.Update(display);

            await _context.SaveChangesAsync();

            return entity.Entity;
        }

        public virtual async Task<List<Queue>> GetQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);

            var servicePointList = display.ServicePoints;

            List<Queue> queues = new List<Queue>();

            foreach (ServicePoint servicePoint in servicePointList)
            {
                //Retrieve queues currently being served by mapped service points
                var servingQueue = await _servicePointMgr.GetServingQueueAsync(servicePoint);

                if (servingQueue != null)
                    queues.Add(servingQueue);
            }

            queues = queues.OrderByDescending(q => q.ServingTimeUTC).ToList();

            /*
            //Use this to retrieve queues of specific statuses from services mapped to service points
            var mappedServices = await GetMappedServiceSet(display);
            var mappedNonWaitingQueues = await GetMappedQueuesSetFromServices(mappedServices);
            */

            return queues;
        }

        public virtual async Task<List<Queue>> GetMissedQueuesAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid);
            var mappedServices = await GetMappedServiceSet(display);
            var mappedMissedQueues = await GetMappedMissedQueuesSet(mappedServices);

            return mappedMissedQueues;
        }

        public virtual async Task<bool> DeleteAsync(Guid guid)
        {
            var display = await RetrieveDisplay(guid, asTrackable: true);

            display.IsDeleted = true;
            _context.Displays.Update(display);
            int changedRowCount = await _context.SaveChangesAsync();

            return changedRowCount > 0;
        }

        public async Task<QCoreCurrentMediaDto> GetCurrentDisplayMediaAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid, asTrackable: true);

            if (display == null)
                return new QCoreCurrentMediaDto { Success = false, IsVideo = false, IsImages = false };

            var hasVideo = display.Medias.Any(m => m.MediaTypeId == (int)MediaTypeEnum.Video);
            var hasImages = display.Medias.Any(m => m.MediaTypeId == (int)MediaTypeEnum.Image);

            List<QCoreMediaInfoDto> mediaList;

            if (hasVideo)
            {
                var video = display.Medias.First(m => m.MediaTypeId == (int)MediaTypeEnum.Video);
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
                mediaList = display.Medias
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


        public async Task AssignVideoAsync(Guid displayGuid, Guid videoGuid)
        {
            var display = await RetrieveDisplay(displayGuid, asTrackable: true);

            var media = await _context.Medias.AsTracking().SingleOrDefaultAsync(m => m.Guid == videoGuid && m.MediaTypeId == (int)MediaTypeEnum.Video);

            if (media == null)
            {
                var errorMsg = $"Unable to find video with guid {videoGuid}!";
                throw new ArgumentException(errorMsg, nameof(videoGuid));
            }

            display.Medias.Clear();
            display.Medias.Add(media);

            _context.Displays.Update(display);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ClearMediaAsync(Guid displayGuid)
        {
            var display = await RetrieveDisplay(displayGuid, asTrackable: true);


            display.Medias.Clear();

            _context.Displays.Update(display);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task AssignImagesAsync(Guid displayGuid, List<Guid> imagesGuids)
        {
            var display = await RetrieveDisplay(displayGuid, asTrackable: true);
            var medias = await _context.Medias.AsTracking().Where(m => imagesGuids.Contains(m.Guid) && m.MediaTypeId == (int)MediaTypeEnum.Image).ToListAsync();
            if (medias.Count != imagesGuids.Count)
            {
                var differenceSet = imagesGuids.ExceptBy(medias.Select(m => m.Guid), (guid) => guid);
                var errorMsg = $"Unable to find images with guids {{{String.Join(",", differenceSet)}}}!";
                throw new ArgumentException(errorMsg, nameof(imagesGuids));
            }
            display.Medias.Clear();
            foreach (var media in medias)
            {
                display.Medias.Add(media);
            }
            _context.Displays.Update(display);
            await _context.SaveChangesAsync();
        }


        protected virtual async Task<List<Database.ServicePoint>> RetrieveMappedServicePoints(List<Guid> mappedServicePointsGuidList)
        {
            List<Database.ServicePoint> servicePointList = await _context.ServicePoints
                                                                            .Include(sp => sp.Services.Where(s => !s.IsDeleted))
                                                                            .AsTracking()
                                                                            .Where(s => mappedServicePointsGuidList.Contains(s.Guid) && !s.IsDeleted).ToListAsync();

            if (servicePointList.Count != mappedServicePointsGuidList.Count)
            {
                var differenceSet = mappedServicePointsGuidList.ExceptBy(servicePointList.Select(sp => sp.Guid), (guid) => guid);

                throw new ArgumentException($"Unable to find mapped service points with GUIDs {{{String.Join(",", differenceSet)}}}");
            }

            return servicePointList;
        }

        protected virtual async Task ValidateDisplayBeforeUpdateInsert(Display display)
        {
            if (display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {display.Guid}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            //Try to find duplicate names in the system
            bool duplicateNameFound = await _context.Displays.AnyAsync(d => d.Name == display.Name &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateNameFound)
            {
                var errorMsg = $"Duplicate name found in database for display: {display.Name}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            if (display.Code.IsNullOrEmpty())
            {
                var errorMsg = $"Invalid code for display: {display.Code}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }

            //Try to find duplicate code in the system if not null/empty
            bool duplicateCodeFound = await _context.Displays.AnyAsync(d => d.Code == display.Code &&
                                                                                !d.IsDeleted &&
                                                                                d.Guid != display.Guid);
            if (duplicateCodeFound)
            {
                var errorMsg = $"Duplicate code found in database for display: {display.Code}!";
                throw new ArgumentException(errorMsg, nameof(display));
            }
        }

        protected virtual async Task<Display> RetrieveDisplay(Guid guid, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(guid, null, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Display> RetrieveDisplay(int id, bool throwIfDeleted = true, bool asTrackable = false)
        {
            return await RetrieveDisplayHelper(null, id, throwIfDeleted, asTrackable);
        }

        protected virtual async Task<Display> RetrieveDisplayHelper(Guid? guid, int? id, bool throwIfDeleted = true, bool asTracking = false)
        {
            if (guid == null && id == null)
            {
                throw new ArgumentNullException(nameof(guid) + " " + nameof(id));
            }

            var queryString = _context.Displays
                                        .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                                .ThenInclude(s => s.Queues)
                                        .Include(d => d.Medias.Where(m => !m.IsDeleted))
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var display = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if (display == null)
            {
                var errorMsg = $"Unable to find display with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if (throwIfDeleted && display.IsDeleted)
            {
                var errorMsg = $"Attempting to access a deleted display of {(id.HasValue ? "id " + id : "guid " + guid)}";
                throw new InvalidOperationException(errorMsg);
            }

            return display;

        }


        protected virtual async Task<HashSet<Service>> GetMappedServiceSet(Display display)
        {
            //Sort queues by creation time
            HashSet<Service> serviceSet = new HashSet<Service>();
            foreach (var servicePoint in display.ServicePoints)
            {
                if (servicePoint.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                serviceSet.UnionWith(servicePoint.Services);
            }

            return serviceSet;
        }




        protected virtual async Task<List<Queue>> GetMappedQueuesSetFromServices(HashSet<Service> services)
        {
            //Sort queues by creation time
            SortedSet<Queue> queueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.ServingTimeUTC, rhs.ServingTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                int[] releventQueueStatusArr = [(int)QueueStatusEnum.Serving,
                                              ];

                queueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && releventQueueStatusArr.Contains(q.StatusId)));
            }

            //Load data that should appear
            foreach (var queue in queueSet)
            {
                await _context.Entry(queue).Reference(q => q.CurrentServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return queueSet.Take(_queueNumToRetrieve).ToList();
        }

        protected virtual async Task<List<Queue>> GetMappedMissedQueuesSet(HashSet<Service> services)
        {
            //Sort queues by creation time
            SortedSet<Queue> missQueueSet = new SortedSet<Queue>(
                Comparer<Queue>.Create(
                    (lhs, rhs) => -Nullable.Compare(lhs.EndTimeUTC, rhs.EndTimeUTC)
                )
            );
            foreach (var service in services)
            {
                if (service.IsDeleted)
                    continue;

                //Combine all relevant queues under mapped services
                missQueueSet.UnionWith(
                    service.Queues.Where(q => !q.IsArchived && q.StatusId == (int)QueueStatusEnum.Missed));
            }

            //Load data that should appear
            foreach (var queue in missQueueSet)
            {
                await _context.Entry(queue).Reference(q => q.CurrentServicePoint).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Service).LoadAsync();
                await _context.Entry(queue).Reference(q => q.Status).LoadAsync();
            }

            return missQueueSet.Take(_missedQueueNumToRetrieve).ToList();
        }

        private string? ValidateVideoFile(IFormFile file)
        {
            const long maxSize = 2000 * 1024 * 1024; // 2GB
            var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".mkv" };

            if (file.Length == 0)
                return "File is empty";

            if (file.Length > maxSize)
                return $"File exceeds maximum size of {maxSize / (1024 * 1024)}MB";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return $"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}";

            return null;
        }

        private string SanitizeFileName(string fileName)
        {
            // Remove invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));

            // Remove extra spaces and trim
            sanitized = Regex.Replace(sanitized, @"\s+", "_").Trim();

            // Limit length
            if (sanitized.Length > 50)
                sanitized = sanitized.Substring(0, 50);

            return sanitized;
        }
    }
}


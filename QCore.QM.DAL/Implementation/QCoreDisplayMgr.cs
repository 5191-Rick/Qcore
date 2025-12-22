using AutoMapper;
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

namespace QCore.QM.DAL.Implementation
{
    public class QCoreDisplayMgr : IQCoreDisplayMgr
    {
        private readonly QCoreContext _context;
        private readonly ILogger<QCoreDisplayMgr> _logger;
        private readonly IQCoreServicePointMgr _servicePointMgr;
        private readonly IConfiguration _configuration;
        private readonly IQCoreAuditMgr _auditMgr;
        private readonly INodaClock _clock;

        private readonly int _queueNumToRetrieve = 50;
        private readonly int _missedQueueNumToRetrieve = 30;
        private int _maxVideoFilesToKeep = 10;

        public QCoreDisplayMgr(QCoreContext context, ILogger<QCoreDisplayMgr> logger,
            IQCoreServicePointMgr servicePointMgr, IConfiguration configuration, IQCoreAuditMgr auditMgr, INodaClock clock)
        {
            _context = context;
            _logger = logger;
            _servicePointMgr = servicePointMgr;
            _configuration = configuration;
            _auditMgr = auditMgr;
            _clock = clock;

            if (int.TryParse(_configuration["MaxVideoFilesToKeep"], out int maxFiles))
            {
                _maxVideoFilesToKeep = maxFiles;
            }
        }

        public async Task<Display> GetDisplayViaCode(string code)
        {
            var kiosk = await _context.Displays
                                        .Include(d => d.ServicePoints.Where(s => !s.IsDeleted))
                                            .ThenInclude(s => s.Services.Where(s => !s.IsDeleted))
                                                .ThenInclude(s => s.Queues)
                                        .Where(d => d.Code != null && d.Code != "" && !d.IsDeleted)
                                        .SingleOrDefaultAsync(k => k.Code == code);

            if(kiosk == null)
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

                if(servingQueue != null)
                    queues.Add(servingQueue);
            }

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



        public virtual async Task<QCoreDisplayVideoUploadResultDto> UploadVideoAsync(
     QCoreDisplayVideoUploadDto data,
     Func<IFormFile, string?> validateFile,
     Func<string> getMediaPath,
     Func<string, string> sanitizeFileName)
        {
            if (data.Files == null || data.Files.Count == 0)
            {
                return new QCoreDisplayVideoUploadResultDto
                {
                    Success = false,
                    Error = "No files uploaded"
                };
            }

            var mediaDir = getMediaPath();

            // Create directory if doesn't exist
            if (!Directory.Exists(mediaDir))
            {
                Directory.CreateDirectory(mediaDir);
            }

            // Check if upload would exceed limit
            var currentVideoCount = Directory.GetFiles(mediaDir, "*.*").Length;
            var totalAfterUpload = currentVideoCount + data.Files.Count;

            if (totalAfterUpload > _maxVideoFilesToKeep)
            {
                return new QCoreDisplayVideoUploadResultDto
                {
                    Success = false,
                    Error = $"Upload would exceed maximum limit ({_maxVideoFilesToKeep}). Current: {currentVideoCount}, Attempting to upload: {data.Files.Count}"
                };
            }

            var uploadedVideos = new List<QCoreDisplayVideoInfoDto>();
            var errors = new List<string>();
            var mediaBaseUrl = _configuration["mediaBaseUrl"] ?? "";

            // Process each file
            foreach (var file in data.Files)
            {
                // Validate file
                var validationError = validateFile(file);
                if (validationError != null)
                {
                    errors.Add($"{file.FileName}: {validationError}");
                    continue;
                }

                // Generate filename
                var originalFileName = Path.GetFileNameWithoutExtension(file.FileName);
                var extension = Path.GetExtension(file.FileName);
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"); // Added milliseconds for uniqueness
                var safeFileName = sanitizeFileName(originalFileName);
                var newFileName = $"{safeFileName}_{timestamp}{extension}";

                var filePath = Path.Combine(mediaDir, newFileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileInfo = new FileInfo(filePath);
                var fullUrl = string.IsNullOrEmpty(mediaBaseUrl)
                    ? $"/media/display-videos/{newFileName}"
                    : $"{mediaBaseUrl}/media/display-videos/{newFileName}";

                uploadedVideos.Add(new QCoreDisplayVideoInfoDto
                {
                    Filename = newFileName,
                    Size = fileInfo.Length,
                    UploadTime = fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    WebPath = $"/media/display-videos/{newFileName}",
                    FullUrl = fullUrl
                });

                _logger.LogInformation("Video uploaded successfully: {FileName}", newFileName);
            }

            if (uploadedVideos.Count == 0)
            {
                return new QCoreDisplayVideoUploadResultDto
                {
                    Success = false,
                    Error = $"No files uploaded successfully. Errors: {string.Join("; ", errors)}"
                };
            }

            var message = uploadedVideos.Count == 1
                ? "1 video uploaded successfully"
                : $"{uploadedVideos.Count} videos uploaded successfully";

            if (errors.Any())
            {
                message += $" ({errors.Count} failed: {string.Join(", ", errors)})";
            }

            return new QCoreDisplayVideoUploadResultDto
            {
                Success = true,
                UploadedVideos = uploadedVideos,
                Message = message
            };
        }

        public virtual Task<QCoreDisplayVideoListResultDto> ListVideosAsync(Func<string> getMediaPath)
        {
            var mediaDir = getMediaPath();

            if (!Directory.Exists(mediaDir))
            {
                return Task.FromResult(new QCoreDisplayVideoListResultDto
                {
                    Success = true,
                    Files = new List<QCoreDisplayVideoInfoDto>(),
                    MaxVideosAllowed = _maxVideoFilesToKeep
                });
            }

            // Get all video files
            var videoFiles = Directory.GetFiles(mediaDir, "*.*")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTime)
                .Select(f => new QCoreDisplayVideoInfoDto
                {
                    Filename = f.Name,
                    Size = f.Length,
                    UploadTime = f.CreationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    WebPath = $"/media/display-videos/{f.Name}"
                })
                .ToList();

            var mediaBaseUrl = _configuration["mediaBaseUrl"] ?? "http://localhost";

            // Add full URLs
            foreach (var video in videoFiles)
            {
                video.FullUrl = $"{mediaBaseUrl}{video.WebPath}";
            }

            return Task.FromResult(new QCoreDisplayVideoListResultDto
            {
                Success = true,
                Files = videoFiles,
                MaxVideosAllowed = _maxVideoFilesToKeep,
                IsAtLimit = videoFiles.Count >= _maxVideoFilesToKeep
            });
        }

        public virtual async Task<QCoreDisplayVideoDeleteResultDto> DeleteVideoAsync(
            QCoreDisplayVideoDeleteDto data,
            Func<string> getMediaPath)
        {
            if (string.IsNullOrEmpty(data.Filename))
            {
                return new QCoreDisplayVideoDeleteResultDto
                {
                    Success = false,
                    Error = "Filename parameter required"
                };
            }

            // Get file path in server
            var mediaDir = getMediaPath();
            var filePath = Path.Combine(mediaDir, data.Filename);

            if (!File.Exists(filePath))
            {
                return new QCoreDisplayVideoDeleteResultDto
                {
                    Success = false,
                    Error = "File not found"
                };
            }

            // Delete file
            File.Delete(filePath);

            _logger.LogInformation("Video deleted successfully: {FileName}", data.Filename);

            return new QCoreDisplayVideoDeleteResultDto
            {
                Success = true,
                Message = $"Video '{data.Filename}' deleted successfully from server"
            };
        }

        public virtual Task<QCoreDisplayCurrentVideoDto> GetCurrentVideoAsync(Func<string> getMediaPath)
        {
            var mediaDir = getMediaPath();

            if (!Directory.Exists(mediaDir))
            {
                return Task.FromResult(new QCoreDisplayCurrentVideoDto
                {
                    Success = true,
                    HasVideo = false
                });
            }

            // Get the most recent video file
            var latestFile = Directory.GetFiles(mediaDir, "*.*")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTime)
                .FirstOrDefault();

            if (latestFile == null)
            {
                return Task.FromResult(new QCoreDisplayCurrentVideoDto
                {
                    Success = true,
                    HasVideo = false
                });
            }

            var mediaBaseUrl = _configuration["mediaBaseUrl"] ?? "http://localhost";

            return Task.FromResult(new QCoreDisplayCurrentVideoDto
            {
                Success = true,
                HasVideo = true,
                Filename = latestFile.Name,
                FullUrl = $"{mediaBaseUrl}/media/display-videos/{latestFile.Name}",
                UploadTime = latestFile.CreationTime.ToString("yyyy-MM-dd HH:mm:ss")
            });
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
            if(display.IsDeleted)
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
                                        .AsQueryable();

            if (asTracking)
                queryString = queryString.AsTracking();

            var display = await queryString.SingleOrDefaultAsync(s => s.Guid == guid || s.Id == id);


            if(display == null)
            {
                var errorMsg = $"Unable to find display with {(id.HasValue ? "id of " + id : "guid of " + guid)}";
                throw new ArgumentException(errorMsg, id.HasValue ? nameof(id) : nameof(guid));
            }

            if(throwIfDeleted && display.IsDeleted)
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
                int[] releventQueueStatusArr =[(int)QueueStatusEnum.Serving,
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
    }
}


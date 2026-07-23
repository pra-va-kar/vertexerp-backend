using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Service.AwsService;

namespace VertexERP.Service.Policy
{
    public class PolicyService : IPolicyService
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IAwsService _awsService;

        public PolicyService(IPolicyRepository policyRepository, IAwsService awsService)
        {
            _policyRepository = policyRepository;
            _awsService = awsService;
        }
        public async Task<List<PolicyResponse>> GetAll()
        {
            var policies = (await _policyRepository.FindByCondition(x => x.IsArchieved == false)).ToList();
            var allPolicies = new List<PolicyResponse>();
            foreach (var policy in policies)
            {
                string fileUrl = policy.DocumentS3Key;
                string documentName = Path.GetFileName(policy.DocumentS3Key);
                if (!string.IsNullOrWhiteSpace(fileUrl))
                {
                    policy.DocumentS3Key = await _awsService.GetDocumentUrl(fileUrl);
                }
                allPolicies.Add(new PolicyResponse
                {
                    Name = policy.PolicyName,
                    DocumentName = documentName,
                    DocumentUrl = policy.DocumentS3Key,
                    UpdatedOn = policy.UpdatedOn.HasValue
                ? DateOnly.FromDateTime(policy.UpdatedOn.Value.DateTime)
                : DateOnly.FromDateTime(policy.CreatedOn.Value.DateTime)
                });
            }
            return allPolicies;
        }
        public async Task<dynamic> GetArchivedPolicy()
        {
            var policies = (await _policyRepository.FindByCondition(x => x.IsArchieved == true)).ToList();
            var allPolicies = new List<PolicyResponse>();
            foreach (var policy in policies)
            {
                string fileUrl = policy.DocumentS3Key;
                string documentName = Path.GetFileName(policy.DocumentS3Key);
                if (!string.IsNullOrWhiteSpace(fileUrl))
                {
                    policy.DocumentS3Key = await _awsService.GetDocumentUrl(fileUrl);
                }
                allPolicies.Add(new PolicyResponse
                {
                    Name = policy.PolicyName,
                    DocumentName = documentName,
                    DocumentUrl = policy.DocumentS3Key,
                    UpdatedOn = policy.UpdatedOn.HasValue
                ? DateOnly.FromDateTime(policy.UpdatedOn.Value.DateTime)
                : DateOnly.FromDateTime(policy.CreatedOn.Value.DateTime)
                });
            }
            var groupedPolicies = allPolicies
                .GroupBy(p => p.Name)
                .Select(g => new
                {
                    PolicyName = g.Key,
                    Versions = g.Select(p => new
                    {
                        DocumentName = string.Join("_", p.DocumentName.Split('_').Skip(1)),
                        DocumentUrl = p.DocumentUrl,
                        UpdatedOn = p.UpdatedOn
                    }).ToList()
                }).ToList();

            return groupedPolicies;
        }
        public async Task<string> CreateOrEdit(List<PolicyDTO> dtoList, string loggedInUserId)
        {
            var result = new List<string>();
            var newPolicies = new List<PolicyDocuments>();

            foreach (var dto in dtoList)
            {
                var existingPolicy = (await _policyRepository.FindByCondition(x => x.PolicyName.ToLower() == dto.Name.ToLower() && x.IsArchieved == false)).FirstOrDefault();
                if (existingPolicy == null)
                {
                    var guid = Guid.NewGuid();
                    var s3BucketFilePath = string.Empty;
                    if (dto.Document != null)
                    {
                        s3BucketFilePath = "Policy/" + dto.Name + "/" + guid.ToString() + "_" + Path.GetFileName(dto.Document.FileName);
                        await _awsService.UploadFileAsync(dto.Document, s3BucketFilePath);
                    }
                    var policy = new PolicyDocuments()
                    {
                        PolicyName = dto.Name,
                        DocumentS3Key = s3BucketFilePath,
                        IsArchieved = false,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now,
                        UpdatedOn = DateTimeOffset.Now,
                    };
                    newPolicies.Add(policy);
                    result.Add($"Policy has been created: {dto.Name}");
                }
                else
                {
                    existingPolicy.IsArchieved = true;
                    existingPolicy.UpdatedOn = DateTimeOffset.Now;
                    existingPolicy.UpdatedBy = loggedInUserId;
                    await _policyRepository.Update(existingPolicy);
                    await _policyRepository.SaveChanges();
                    var guid = Guid.NewGuid();
                    var s3BucketFilePath = string.Empty;
                    if (dto.Document != null)
                    {
                        s3BucketFilePath = "Policy/" + dto.Name + "/" + guid.ToString() + "_" + Path.GetFileName(dto.Document.FileName);
                        await _awsService.UploadFileAsync(dto.Document, s3BucketFilePath);
                    }
                    else
                    {
                        s3BucketFilePath = existingPolicy.DocumentS3Key;
                    }
                    var policy = new PolicyDocuments()
                    {
                        PolicyName = dto.Name,
                        DocumentS3Key = s3BucketFilePath,
                        IsArchieved = false,
                        CreatedBy = loggedInUserId,
                        CreatedOn = DateTimeOffset.Now,
                        UpdatedOn = DateTimeOffset.Now,
                        UpdatedBy = loggedInUserId,
                    };
                    newPolicies.Add(policy);
                    result.Add($"Policy has been updated: {dto.Name}");
                }
            }
            if (newPolicies.Any())
            {
                await _policyRepository.AddRange(newPolicies);
                await _policyRepository.SaveChanges();
            }
            return string.Join(", ", result);
        }
        public async Task<string> Delete(string name, string loggedInUserId)
        {
            var policy = (await _policyRepository.FindByCondition(p => p.PolicyName.ToLower() == name.ToLower() && p.IsArchieved == false)).FirstOrDefault();
            if (policy == null)
            {
                return ("Policy not found.");
            }
            policy.UpdatedBy = loggedInUserId;
            policy.IsArchieved = true;
            await _policyRepository.Update(policy);
            await _policyRepository.SaveChanges();
            return ($"{policy.PolicyName} Policy has been deleted.");
        }
    }
}
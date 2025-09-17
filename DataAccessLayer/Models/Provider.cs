using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;


namespace DataAccessLayer.Models
{
    public class Provider
    {
        public int TotalCount { get; set; }
        public string? Status { get; set; }
        public string? ProviderName { get; set; }
        public string? ProviderType { get; set; }
        public string? ProviderNPI { get; set; }
        public string? ProviderContact { get; set; }
        public string? ProviderEmailID { get; set; }
        public string? ProviderApplicationSubmitDate { get; set; }
        public string? ApplicationStatus { get; set; }
        public string? User { get; set; }
        public string? AllocationDate { get; set; }
        public string? RequestType { get; set; }
        public string? StateApplicationForm { get; set; }
        public string? SubmittedDocuments { get; set; }
        public string? AlreadyCredIn24Months { get; set; }
        public string? NPDB_Check { get; set; }
        public string? Federal_StateOIG { get; set; }
        public string? SAM { get; set; }
        public string? StateLicenseVerification { get; set; }
        public string? DEA_Registration { get; set; }
        public string? BoardCertificationVerification { get; set; }
        public string? EducationVerification { get; set; }
        public string? MedicareOptOutQuery { get; set; }
        public string? InitialRequestDate { get; set; }
        public string? FollowUp1 { get; set; }
        public string? FollowUp2 { get; set; }
        public string? FollowUp3 { get; set; }
        public string? CommitteeSubmitDate { get; set; }
        public string? CommitteeDecisionDate { get; set; }
        public string? Comments { get; set; }

    }
}

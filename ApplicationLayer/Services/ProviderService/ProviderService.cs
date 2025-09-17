using DataAccessLayer.Models;
using Infrastructure.ProviderRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.ProviderService
{
    public class ProviderService : IProviderService
    {
        private readonly IProviderRepository _providerRepository;

        public ProviderService(IProviderRepository providerRepository)
        {
            _providerRepository = providerRepository;
        }

        //public List<Provider> GetAllProviders()
        //{
        //    // Assuming GetProviders returns a DataTable, we need to convert it to a List<Provider>
        //    DataTable providersTable = _providerRepository.GetProviders();
        //    List<Provider> providers = new List<Provider>();
        //    if (providersTable != null && providersTable.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < providersTable.Rows.Count; i++)
        //        {
        //            DataRow dr = providersTable.Rows[i];
        //            providers.Add(new Provider
        //            {
        //                Status = dr["Status"] != DBNull.Value ? Convert.ToString(dr["Status"]) : "",
        //                ProviderName = dr["ProviderName"] != DBNull.Value ? Convert.ToString(dr["ProviderName"]) : "",
        //                ProviderType = dr["ProviderType"] != DBNull.Value ? Convert.ToString(dr["ProviderType"]) : "",
        //                ProviderNPI = dr["ProviderNPI"] != DBNull.Value ? Convert.ToString(dr["ProviderNPI"]) : "",
        //                ProviderContact = dr["ProviderContact"] != DBNull.Value ? Convert.ToString(dr["ProviderContact"]) : "",
        //                ProviderEmail = dr["ProviderEmailID"] != DBNull.Value ? Convert.ToString(dr["ProviderEmailID"]) : "",
        //                ApplicationSubmitDate = dr["ProviderApplicationSubmitDate"] != DBNull.Value ? Convert.ToString(dr["ProviderApplicationSubmitDate"]) : "",
        //                ApplicationStatus = dr["ApplicationStatus"] != DBNull.Value ? Convert.ToString(dr["ApplicationStatus"]) : "",
        //                User = dr["User"] != DBNull.Value ? Convert.ToString(dr["User"]) : "",
        //                AllocationDate = dr["AllocationDate"] != DBNull.Value ? Convert.ToString(dr["AllocationDate"]) : "",
        //                RequestType = dr["RequestType"] != DBNull.Value ? Convert.ToString(dr["RequestType"]) : "",
        //                StateApplication = dr["StateApplicationForm"] != DBNull.Value ? dr["StateApplicationForm"].ToString() : "",
        //                SubmittedDocument = dr["SubmittedDocuments"] != DBNull.Value ? Convert.ToString(dr["SubmittedDocuments"]) : "",
        //                AlreadyCredIn24Months = dr["AlreadyCredIn24Months"] != DBNull.Value ? Convert.ToString(dr["AlreadyCredIn24Months"]) : "",
        //                NPDBCheck = dr["NPDB_Check"] != DBNull.Value ? Convert.ToString(dr["NPDB_Check"]) : "",
        //                FederalStateOIG = dr["Federal_StateOIG"] != DBNull.Value ? Convert.ToString(dr["Federal_StateOIG"]) : "",
        //                SAM = dr["SAM"] != DBNull.Value ? Convert.ToString(dr["SAM"]) : "",
        //                StateLicenseVerification = dr["StateLicenseVerification"] != DBNull.Value ? Convert.ToString(dr["StateLicenseVerification"]) : "",
        //                DEARegistration = dr["DEA_Registration"] != DBNull.Value ? dr["DEA_Registration"].ToString() : "",
        //                BoardCertificationVerification = dr["BoardCertificationVerification"] != DBNull.Value ? Convert.ToString(dr["BoardCertificationVerification"]) : "",
        //                EducationVerification = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["EducationVerification"]) : "",
        //                MedicareOptOutQuery = dr["MedicareOptOutQuery"] != DBNull.Value ? Convert.ToString(dr["MedicareOptOutQuery"]) : "",
        //                InitialRequestDate = dr["InitialRequestDate"] != DBNull.Value ? Convert.ToString(dr["InitialRequestDate"]) : "",
        //                FollowUp1 = dr["FollowUp1"] != DBNull.Value ? Convert.ToString(dr["FollowUp1"]) : "",
        //                FollowUp2 = dr["FollowUp2"] != DBNull.Value ? Convert.ToString(dr["FollowUp2"]) : "",
        //                FollowUp3 = dr["FollowUp3"] != DBNull.Value ? dr["FollowUp3"].ToString() : "",
        //                CommitteeSubmitDate = dr["CommitteeSubmitDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeSubmitDate"]) : "",
        //                CommitteeDecisionDate = dr["CommitteeDecisionDate"] != DBNull.Value ? Convert.ToString(dr["CommitteeDecisionDate"]) : "",
        //                Comments = dr["Comments"] != DBNull.Value ? Convert.ToString(dr["Comments"]) : ""
        //            });
        //        }
        //    }
        //    return providers;
        //}

        public async Task<List<Provider>> GetProvidersDataAsync(string providerNpi, int recordType, string userId, int pageNumber, int pageSize)
        {
            return await _providerRepository.GetProviderDataAsync(providerNpi, recordType, userId, pageNumber, pageSize);
        }
    }
}

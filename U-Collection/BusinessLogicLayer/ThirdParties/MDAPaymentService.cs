// Decompiled with JetBrains decompiler
// Type: MDAPaymentService.AssessmentDataContractNTRAssessment
// Assembly: App_Code, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 59160763-6523-4BFE-91DB-812C1F9393DD
// Assembly location: C:\Users\RICHARD KALIBATTA\Desktop\IA FOR BANKS\PRNS\PRNS\bin\App_Code.dll

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;   
using System.Configuration; 
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols; 

namespace MDAPaymentService
{
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "AssessmentDataContract.NTRAssessment")]
    [DesignerCategory("code")]
    [DebuggerStepThrough]
    [Serializable]
    public partial class AssessmentDataContractNTRAssessment
    {
        private int nTRAmountField;
        private bool nTRAmountFieldSpecified;
        private string nTRTaxHeadField;
        private string nTRTaxHeadDescField;
        private string statusCodeField;
        private string statusDescField;

        public int NTRAmount
        {
            get
            {
                return nTRAmountField;
            }
            set
            {
                nTRAmountField = value;
            }
        }

        [XmlIgnore]
        public bool NTRAmountSpecified
        {
            get
            {
                return nTRAmountFieldSpecified;
            }
            set
            {
                nTRAmountFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NTRTaxHead
        {
            get
            {
                return nTRTaxHeadField;
            }
            set
            {
                nTRTaxHeadField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NTRTaxHeadDesc
        {
            get
            {
                return nTRTaxHeadDescField;
            }
            set
            {
                nTRTaxHeadDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusCode
        {
            get
            {
                return statusCodeField;
            }
            set
            {
                statusCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusDesc
        {
            get
            {
                return statusDescField;
            }
            set
            {
                statusDescField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "BankAccountDetailsContract.BankAccountDetails")]
    [DebuggerStepThrough]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class BankAccountDetailsContractBankAccountDetails
    {
        private string accountNameField;
        private string accountNumberField;
        private string bankCodeField;
        private string bankNameField;
        private string errorCodeField;
        private string errorDescField;

        [XmlElement(IsNullable = true)]
        public string AccountName
        {
            get
            {
                return accountNameField;
            }
            set
            {
                accountNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string AccountNumber
        {
            get
            {
                return accountNumberField;
            }
            set
            {
                accountNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string BankCode
        {
            get
            {
                return bankCodeField;
            }
            set
            {
                bankCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string BankName
        {
            get
            {
                return bankNameField;
            }
            set
            {
                bankNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }
    }

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class CancelPRNCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal CancelPRNCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public CancelPRNResponse Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (CancelPRNResponse)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void CancelPRNCompletedEventHandler(object sender, CancelPRNCompletedEventArgs e);

    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [Serializable]
    public class CancelPRNResponse
    {
        private string errorCodeField;
        private string errorDescField;

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }
    }

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class CheckPRNStatusCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal CheckPRNStatusCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public PRNStatusDataContractPRNStatus Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (PRNStatusDataContractPRNStatus)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void CheckPRNStatusCompletedEventHandler(
      object sender,
      CheckPRNStatusCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class CheckPRNStatusPythonCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal CheckPRNStatusPythonCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public PRNStatusDataContractPRNStatus Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (PRNStatusDataContractPRNStatus)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void CheckPRNStatusPythonCompletedEventHandler(
      object sender,
      CheckPRNStatusPythonCompletedEventArgs e);

    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    public class CheckStampDutyStatusCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal CheckStampDutyStatusCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public StampDutyStatusContractStampDutyTinStatus Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (StampDutyStatusContractStampDutyTinStatus)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void CheckStampDutyStatusCompletedEventHandler(
      object sender,
      CheckStampDutyStatusCompletedEventArgs e);

    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    public class CheckTaxClearanceStatusCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal CheckTaxClearanceStatusCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public TaxClearanceStatusDataContractTaxClearanceStatus Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (TaxClearanceStatusDataContractTaxClearanceStatus)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void CheckTaxClearanceStatusCompletedEventHandler(
      object sender,
      CheckTaxClearanceStatusCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class ClientRegistration
    {
        private string contactNumberField;
        private string countyField;
        private string districtField;
        private string errorCodeField;
        private string errorDescField;
        private string isCustomsAgentField;
        private string isLicenseValidField;
        private string licenseNumberField;
        private string mobileNumberField;
        private string postalAddressField;
        private string registrationStatusField;
        private string subCountyField;
        private string tINField;
        private string taxPayerEmailField;
        private string taxPayerNameField;
        private string telephoneNumberField;
        private string typeofUserField;
        private string villageField;

        [XmlElement(IsNullable = true)]
        public string ContactNumber
        {
            get
            {
                return contactNumberField;
            }
            set
            {
                contactNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string County
        {
            get
            {
                return countyField;
            }
            set
            {
                countyField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string District
        {
            get
            {
                return districtField;
            }
            set
            {
                districtField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string IsCustomsAgent
        {
            get
            {
                return isCustomsAgentField;
            }
            set
            {
                isCustomsAgentField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string IsLicenseValid
        {
            get
            {
                return isLicenseValidField;
            }
            set
            {
                isLicenseValidField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string LicenseNumber
        {
            get
            {
                return licenseNumberField;
            }
            set
            {
                licenseNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MobileNumber
        {
            get
            {
                return mobileNumberField;
            }
            set
            {
                mobileNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PostalAddress
        {
            get
            {
                return postalAddressField;
            }
            set
            {
                postalAddressField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string RegistrationStatus
        {
            get
            {
                return registrationStatusField;
            }
            set
            {
                registrationStatusField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SubCounty
        {
            get
            {
                return subCountyField;
            }
            set
            {
                subCountyField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TIN
        {
            get
            {
                return tINField;
            }
            set
            {
                tINField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerEmail
        {
            get
            {
                return taxPayerEmailField;
            }
            set
            {
                taxPayerEmailField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerName
        {
            get
            {
                return taxPayerNameField;
            }
            set
            {
                taxPayerNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TelephoneNumber
        {
            get
            {
                return telephoneNumberField;
            }
            set
            {
                telephoneNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TypeofUser
        {
            get
            {
                return typeofUserField;
            }
            set
            {
                typeofUserField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Village
        {
            get
            {
                return villageField;
            }
            set
            {
                villageField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "EPSPRNRequestDataContract.EPSPRNRequest")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [Serializable]
    public class EPSPRNRequestDataContractEPSPRNRequest
    {
        private string etaxHeadCodeField;
        private string offenceAmountField;
        private string surchargeAmountField;
        private string taxHeadNameField;
        private string taxPayerNameField;
        private string ticketNoField;

        [XmlElement(IsNullable = true)]
        public string EtaxHeadCode
        {
            get
            {
                return etaxHeadCodeField;
            }
            set
            {
                etaxHeadCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string OffenceAmount
        {
            get
            {
                return offenceAmountField;
            }
            set
            {
                offenceAmountField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SurchargeAmount
        {
            get
            {
                return surchargeAmountField;
            }
            set
            {
                surchargeAmountField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxHeadName
        {
            get
            {
                return taxHeadNameField;
            }
            set
            {
                taxHeadNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerName
        {
            get
            {
                return taxPayerNameField;
            }
            set
            {
                taxPayerNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TicketNo
        {
            get
            {
                return ticketNoField;
            }
            set
            {
                ticketNoField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "EPSPRNResponseDataContract.EPSPRNResponse")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [Serializable]
    public class EPSPRNResponseDataContractEPSPRNResponse
    {
        private string errorCodeField;
        private string errorDescField;
        private string pRNField;
        private string searchCodeField;
        private string ticketNoField;

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PRN
        {
            get
            {
                return pRNField;
            }
            set
            {
                pRNField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SearchCode
        {
            get
            {
                return searchCodeField;
            }
            set
            {
                searchCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TicketNo
        {
            get
            {
                return ticketNoField;
            }
            set
            {
                ticketNoField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    public class GetAssessmentAmountCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetAssessmentAmountCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public AssessmentDataContractNTRAssessment[] Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (AssessmentDataContractNTRAssessment[])results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetAssessmentAmountCompletedEventHandler(
      object sender,
      GetAssessmentAmountCompletedEventArgs e);

    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "GetAssessmentDataContract.GetNTRAssessment")]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [Serializable]
    public class GetAssessmentDataContractGetNTRAssessment
    {
        private Decimal additionalFeesField;
        private bool additionalFeesFieldSpecified;
        private Decimal grossAmountField;
        private bool grossAmountFieldSpecified;
        private string nTRTaxHeadCodeField;
        private int noFormsField;
        private bool noFormsFieldSpecified;

        public Decimal AdditionalFees
        {
            get
            {
                return additionalFeesField;
            }
            set
            {
                additionalFeesField = value;
            }
        }

        [XmlIgnore]
        public bool AdditionalFeesSpecified
        {
            get
            {
                return additionalFeesFieldSpecified;
            }
            set
            {
                additionalFeesFieldSpecified = value;
            }
        }

        public Decimal GrossAmount
        {
            get
            {
                return grossAmountField;
            }
            set
            {
                grossAmountField = value;
            }
        }

        [XmlIgnore]
        public bool GrossAmountSpecified
        {
            get
            {
                return grossAmountFieldSpecified;
            }
            set
            {
                grossAmountFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NTRTaxHeadCode
        {
            get
            {
                return nTRTaxHeadCodeField;
            }
            set
            {
                nTRTaxHeadCodeField = value;
            }
        }

        public int NoForms
        {
            get
            {
                return noFormsField;
            }
            set
            {
                noFormsField = value;
            }
        }

        [XmlIgnore]
        public bool NoFormsSpecified
        {
            get
            {
                return noFormsFieldSpecified;
            }
            set
            {
                noFormsFieldSpecified = value;
            }
        }
    }

    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    public class GetClientRegistrationCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetClientRegistrationCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public ClientRegistration Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (ClientRegistration)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetClientRegistrationCompletedEventHandler(
      object sender,
      GetClientRegistrationCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class GetEPSPRNCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetEPSPRNCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public EPSPRNResponseDataContractEPSPRNResponse Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (EPSPRNResponseDataContractEPSPRNResponse)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetEPSPRNCompletedEventHandler(object sender, GetEPSPRNCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class GetEpsTicketDetailCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetEpsTicketDetailCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public EPSPRNRequestDataContractEPSPRNRequest Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (EPSPRNRequestDataContractEPSPRNRequest)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetEpsTicketDetailCompletedEventHandler(
      object sender,
      GetEpsTicketDetailCompletedEventArgs e);

    [DebuggerStepThrough]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DesignerCategory("code")]
    public class GetPRNAIMSCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetPRNAIMSCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetPRNAIMSCompletedEventHandler(
      object sender,
      GetPRNAIMSCompletedEventArgs e);

    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    public class GetPRNCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetPRNCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetPRNCompletedEventHandler(object sender, GetPRNCompletedEventArgs e);

    [DebuggerStepThrough]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DesignerCategory("code")]
    public class GetPRN_Foreign_CurrencyCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetPRN_Foreign_CurrencyCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetPRN_Foreign_CurrencyCompletedEventHandler(  object sender, GetPRN_Foreign_CurrencyCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class GetTaxHeadAssessmentAmountCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetTaxHeadAssessmentAmountCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public TaxDetailContractTaxDetail Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (TaxDetailContractTaxDetail)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetTaxHeadAssessmentAmountCompletedEventHandler(
      object sender,
      GetTaxHeadAssessmentAmountCompletedEventArgs e);


    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    public class GetTaxHeadCodeDetailCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetTaxHeadCodeDetailCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public TaxCodeDataContractTaxCodeData Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (TaxCodeDataContractTaxCodeData)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetTaxHeadCodeDetailCompletedEventHandler(
      object sender,
      GetTaxHeadCodeDetailCompletedEventArgs e);

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class GetURABankAccountDetailsCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal GetURABankAccountDetailsCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public BankAccountDetailsContractBankAccountDetails Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (BankAccountDetailsContractBankAccountDetails)results[0];
            }
        }
    }


    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void GetURABankAccountDetailsCompletedEventHandler(
      object sender,
      GetURABankAccountDetailsCompletedEventArgs e);


    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "PaymentRegistrationDetailDataContract.PaymentRegistrationDetail")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class PaymentRegistrationDetailDataContractPaymentRegistrationDetail
    {
        private string errorCodeField;
        private string errorDescField;
        private string expiryDateField;
        private string pRNField;
        private string searchCodeField;

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ExpiryDate
        {
            get
            {
                return expiryDateField;
            }
            set
            {
                expiryDateField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PRN
        {
            get
            {
                return pRNField;
            }
            set
            {
                pRNField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SearchCode
        {
            get
            {
                return searchCodeField;
            }
            set
            {
                searchCodeField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [DebuggerStepThrough]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "PmtRegistrationDataContract.PaymentRegistration")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class PmtRegistrationDataContractPaymentRegistration
    {
        private Decimal additionalFeesField;
        private bool additionalFeesFieldSpecified;
        private Decimal amountField;
        private bool amountFieldSpecified;
        private DateTime assessmentDateField;
        private bool assessmentDateFieldSpecified;
        private string buildingNameField;
        private string contactNoField;
        private string countyField;
        private string districtField;
        private string emailField;
        private string expiryDaysField;
        private string foreignCurrencyCodeField;
        private Decimal grossAmountField;
        private bool grossAmountFieldSpecified;
        private string localCouncilField;
        private string mobileNoField;
        private int noOfFormsField;
        private bool noOfFormsFieldSpecified;
        private string parishField;
        private string paymentBankCodeField;
        private string paymentModeField;
        private string paymentTypeField;
        private string plotNoField;
        private string referenceNoField;
        private string sRCSystemField;
        private string streetField;
        private string subCountyField;
        private string tINField;
        private string taxHeadField;
        private string taxPayerBankCodeField;
        private string taxPayerNameField;
        private string taxSubHeadField;
        private string traceCentreField;
        private string villageField;

        public Decimal AdditionalFees
        {
            get
            {
                return additionalFeesField;
            }
            set
            {
                additionalFeesField = value;
            }
        }

        [XmlIgnore]
        public bool AdditionalFeesSpecified
        {
            get
            {
                return additionalFeesFieldSpecified;
            }
            set
            {
                additionalFeesFieldSpecified = value;
            }
        }

        public Decimal Amount
        {
            get
            {
                return amountField;
            }
            set
            {
                amountField = value;
            }
        }

        [XmlIgnore]
        public bool AmountSpecified
        {
            get
            {
                return amountFieldSpecified;
            }
            set
            {
                amountFieldSpecified = value;
            }
        }

        public DateTime AssessmentDate
        {
            get
            {
                return assessmentDateField;
            }
            set
            {
                assessmentDateField = value;
            }
        }

        [XmlIgnore]
        public bool AssessmentDateSpecified
        {
            get
            {
                return assessmentDateFieldSpecified;
            }
            set
            {
                assessmentDateFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string BuildingName
        {
            get
            {
                return buildingNameField;
            }
            set
            {
                buildingNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ContactNo
        {
            get
            {
                return contactNoField;
            }
            set
            {
                contactNoField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string County
        {
            get
            {
                return countyField;
            }
            set
            {
                countyField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string District
        {
            get
            {
                return districtField;
            }
            set
            {
                districtField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Email
        {
            get
            {
                return emailField;
            }
            set
            {
                emailField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ExpiryDays
        {
            get
            {
                return expiryDaysField;
            }
            set
            {
                expiryDaysField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ForeignCurrencyCode
        {
            get
            {
                return foreignCurrencyCodeField;
            }
            set
            {
                foreignCurrencyCodeField = value;
            }
        }

        public Decimal GrossAmount
        {
            get
            {
                return grossAmountField;
            }
            set
            {
                grossAmountField = value;
            }
        }

        [XmlIgnore]
        public bool GrossAmountSpecified
        {
            get
            {
                return grossAmountFieldSpecified;
            }
            set
            {
                grossAmountFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string LocalCouncil
        {
            get
            {
                return localCouncilField;
            }
            set
            {
                localCouncilField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MobileNo
        {
            get
            {
                return mobileNoField;
            }
            set
            {
                mobileNoField = value;
            }
        }

        public int NoOfForms
        {
            get
            {
                return noOfFormsField;
            }
            set
            {
                noOfFormsField = value;
            }
        }

        [XmlIgnore]
        public bool NoOfFormsSpecified
        {
            get
            {
                return noOfFormsFieldSpecified;
            }
            set
            {
                noOfFormsFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Parish
        {
            get
            {
                return parishField;
            }
            set
            {
                parishField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentBankCode
        {
            get
            {
                return paymentBankCodeField;
            }
            set
            {
                paymentBankCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentMode
        {
            get
            {
                return paymentModeField;
            }
            set
            {
                paymentModeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentType
        {
            get
            {
                return paymentTypeField;
            }
            set
            {
                paymentTypeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PlotNo
        {
            get
            {
                return plotNoField;
            }
            set
            {
                plotNoField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ReferenceNo
        {
            get
            {
                return referenceNoField;
            }
            set
            {
                referenceNoField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SRCSystem
        {
            get
            {
                return sRCSystemField;
            }
            set
            {
                sRCSystemField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Street
        {
            get
            {
                return streetField;
            }
            set
            {
                streetField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SubCounty
        {
            get
            {
                return subCountyField;
            }
            set
            {
                subCountyField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TIN
        {
            get
            {
                return tINField;
            }
            set
            {
                tINField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxHead
        {
            get
            {
                return taxHeadField;
            }
            set
            {
                taxHeadField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerBankCode
        {
            get
            {
                return taxPayerBankCodeField;
            }
            set
            {
                taxPayerBankCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerName
        {
            get
            {
                return taxPayerNameField;
            }
            set
            {
                taxPayerNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxSubHead
        {
            get
            {
                return taxSubHeadField;
            }
            set
            {
                taxSubHeadField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TraceCentre
        {
            get
            {
                return traceCentreField;
            }
            set
            {
                traceCentreField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Village
        {
            get
            {
                return villageField;
            }
            set
            {
                villageField = value;
            }
        }
    }

    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "PRNStatusDataContract.PRNStatus")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class PRNStatusDataContractPRNStatus
    {
        private string amountPaidField;
        private string countyNameField;
        private string currencyField;
        private string datePaidField;
        private string districtNameField;
        private string errorCodeField;
        private string errorDescField;
        private string feesPerUnitField;
        private string instrumentIDField;
        private string landlineNumberField;
        private string mDANameField;
        private string maxUnitField;
        private string minUnitField;
        private string mobileNumberField;
        private string noOfUnitsField;
        private string pRNField;
        private string paymentBankField;
        private string paymentExpiryDateField;
        private string paymentModeField;
        private string realizationDateField;
        private string referenceNumberField;
        private string searchCodeField;
        private string stationNameField;
        private string statusCodeField;
        private string statusDescField;
        private string subcountyNameField;
        private string tINField;
        private string taxHeadCodeField;
        private string taxHeadNameField;
        private string taxPayerEmailField;
        private string taxPayerNameField;
        private string villageNameField;

        [XmlElement(IsNullable = true)]
        public string AmountPaid
        {
            get
            {
                return amountPaidField;
            }
            set
            {
                amountPaidField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string CountyName
        {
            get
            {
                return countyNameField;
            }
            set
            {
                countyNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Currency
        {
            get
            {
                return currencyField;
            }
            set
            {
                currencyField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string DatePaid
        {
            get
            {
                return datePaidField;
            }
            set
            {
                datePaidField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string DistrictName
        {
            get
            {
                return districtNameField;
            }
            set
            {
                districtNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string FeesPerUnit
        {
            get
            {
                return feesPerUnitField;
            }
            set
            {
                feesPerUnitField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string InstrumentID
        {
            get
            {
                return instrumentIDField;
            }
            set
            {
                instrumentIDField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string LandlineNumber
        {
            get
            {
                return landlineNumberField;
            }
            set
            {
                landlineNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MDAName
        {
            get
            {
                return mDANameField;
            }
            set
            {
                mDANameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MaxUnit
        {
            get
            {
                return maxUnitField;
            }
            set
            {
                maxUnitField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MinUnit
        {
            get
            {
                return minUnitField;
            }
            set
            {
                minUnitField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string MobileNumber
        {
            get
            {
                return mobileNumberField;
            }
            set
            {
                mobileNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NoOfUnits
        {
            get
            {
                return noOfUnitsField;
            }
            set
            {
                noOfUnitsField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PRN
        {
            get
            {
                return pRNField;
            }
            set
            {
                pRNField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentBank
        {
            get
            {
                return paymentBankField;
            }
            set
            {
                paymentBankField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentExpiryDate
        {
            get
            {
                return paymentExpiryDateField;
            }
            set
            {
                paymentExpiryDateField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PaymentMode
        {
            get
            {
                return paymentModeField;
            }
            set
            {
                paymentModeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string RealizationDate
        {
            get
            {
                return realizationDateField;
            }
            set
            {
                realizationDateField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ReferenceNumber
        {
            get
            {
                return referenceNumberField;
            }
            set
            {
                referenceNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SearchCode
        {
            get
            {
                return searchCodeField;
            }
            set
            {
                searchCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StationName
        {
            get
            {
                return stationNameField;
            }
            set
            {
                stationNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusCode
        {
            get
            {
                return statusCodeField;
            }
            set
            {
                statusCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusDesc
        {
            get
            {
                return statusDescField;
            }
            set
            {
                statusDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string SubcountyName
        {
            get
            {
                return subcountyNameField;
            }
            set
            {
                subcountyNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TIN
        {
            get
            {
                return tINField;
            }
            set
            {
                tINField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxHeadCode
        {
            get
            {
                return taxHeadCodeField;
            }
            set
            {
                taxHeadCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxHeadName
        {
            get
            {
                return taxHeadNameField;
            }
            set
            {
                taxHeadNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerEmail
        {
            get
            {
                return taxPayerEmailField;
            }
            set
            {
                taxPayerEmailField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPayerName
        {
            get
            {
                return taxPayerNameField;
            }
            set
            {
                taxPayerNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string VillageName
        {
            get
            {
                return villageNameField;
            }
            set
            {
                villageNameField = value;
            }
        }
    }


    [DesignerCategory("code")]
    [DebuggerStepThrough]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "StampDutyStatusContract.StampDutyTinStatus")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class StampDutyStatusContractStampDutyTinStatus
    {
        private string errorCodeField;
        private string statusField;
        private string tINField;

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string Status
        {
            get
            {
                return statusField;
            }
            set
            {
                statusField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TIN
        {
            get
            {
                return tINField;
            }
            set
            {
                tINField = value;
            }
        }
    }

    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "TaxClearanceStatusDataContract.TaxClearanceStatus")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [Serializable]
    public class TaxClearanceStatusDataContractTaxClearanceStatus
    {
        private string addresseesParticularsField;
        private string certificateIssueDateField;
        private string certificateReferenceNumberField;
        private string errorCodeField;
        private string errorDescField;
        private string purposeOfTCCField;
        private string statusCodeField;
        private string statusDescField;
        private string tINField;
        private string taxPeriodFromField;
        private string taxPeriodToField;
        private string taxpayerBusinessNameField;
        private string taxpayersLegalNameField;
        private string transactionReferenceNumberField;

        [XmlElement(IsNullable = true)]
        public string AddresseesParticulars
        {
            get
            {
                return addresseesParticularsField;
            }
            set
            {
                addresseesParticularsField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string CertificateIssueDate
        {
            get
            {
                return certificateIssueDateField;
            }
            set
            {
                certificateIssueDateField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string CertificateReferenceNumber
        {
            get
            {
                return certificateReferenceNumberField;
            }
            set
            {
                certificateReferenceNumberField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string PurposeOfTCC
        {
            get
            {
                return purposeOfTCCField;
            }
            set
            {
                purposeOfTCCField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusCode
        {
            get
            {
                return statusCodeField;
            }
            set
            {
                statusCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusDesc
        {
            get
            {
                return statusDescField;
            }
            set
            {
                statusDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TIN
        {
            get
            {
                return tINField;
            }
            set
            {
                tINField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPeriodFrom
        {
            get
            {
                return taxPeriodFromField;
            }
            set
            {
                taxPeriodFromField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxPeriodTo
        {
            get
            {
                return taxPeriodToField;
            }
            set
            {
                taxPeriodToField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxpayerBusinessName
        {
            get
            {
                return taxpayerBusinessNameField;
            }
            set
            {
                taxpayerBusinessNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TaxpayersLegalName
        {
            get
            {
                return taxpayersLegalNameField;
            }
            set
            {
                taxpayersLegalNameField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string TransactionReferenceNumber
        {
            get
            {
                return transactionReferenceNumberField;
            }
            set
            {
                transactionReferenceNumberField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "TaxCodeDataContract.TaxCodeData")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [DebuggerStepThrough]
    [Serializable]
    public class TaxCodeDataContractTaxCodeData
    {
        private string taxHeadNameField;

        [XmlElement(IsNullable = true)]
        public string TaxHeadName
        {
            get
            {
                return taxHeadNameField;
            }
            set
            {
                taxHeadNameField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts", TypeName = "TaxDetailContract.TaxDetail")]
    [DebuggerStepThrough]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [Serializable]
    public class TaxDetailContractTaxDetail
    {
        private string currencyField;
        private int nTRAmountField;
        private bool nTRAmountFieldSpecified;
        private string nTRTaxHeadField;
        private string nTRTaxHeadDescField;
        private string statusCodeField;
        private string statusDescField;

        [XmlElement(IsNullable = true)]
        public string Currency
        {
            get
            {
                return currencyField;
            }
            set
            {
                currencyField = value;
            }
        }

        public int NTRAmount
        {
            get
            {
                return nTRAmountField;
            }
            set
            {
                nTRAmountField = value;
            }
        }

        [XmlIgnore]
        public bool NTRAmountSpecified
        {
            get
            {
                return nTRAmountFieldSpecified;
            }
            set
            {
                nTRAmountFieldSpecified = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NTRTaxHead
        {
            get
            {
                return nTRTaxHeadField;
            }
            set
            {
                nTRTaxHeadField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string NTRTaxHeadDesc
        {
            get
            {
                return nTRTaxHeadDescField;
            }
            set
            {
                nTRTaxHeadDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusCode
        {
            get
            {
                return statusCodeField;
            }
            set
            {
                statusCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string StatusDesc
        {
            get
            {
                return statusDescField;
            }
            set
            {
                statusDescField = value;
            }
        }
    }

    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class UpdateBankCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] results;

        internal UpdateBankCompletedEventArgs(
          object[] results,
          Exception exception,
          bool cancelled,
          object userState)
            : base(exception, cancelled, userState)
        {
            results = results;
        }

        public UpdateBankResponse Result
        {
            get
            {
                RaiseExceptionIfNecessary();
                return (UpdateBankResponse)results[0];
            }
        }
    }

    [GeneratedCode("wsdl", "4.6.1055.0")]
    public delegate void UpdateBankCompletedEventHandler(
      object sender,
      UpdateBankCompletedEventArgs e);

    [DesignerCategory("code")]
    [DebuggerStepThrough]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    [XmlType(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts")]
    [Serializable]
    public class UpdateBankResponse
    {
        private string errorCodeField;
        private string errorDescField;
        private string bankCodeField;
        private string prnDataField;

        [XmlElement(IsNullable = true)]
        public string ErrorCode
        {
            get
            {
                return errorCodeField;
            }
            set
            {
                errorCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string ErrorDesc
        {
            get
            {
                return errorDescField;
            }
            set
            {
                errorDescField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string bankCode
        {
            get
            {
                return bankCodeField;
            }
            set
            {
                bankCodeField = value;
            }
        }

        [XmlElement(IsNullable = true)]
        public string prnData
        {
            get
            {
                return prnDataField;
            }
            set
            {
                prnDataField = value;
            }
        }
    }

    [DesignerCategory("code")]
    [DebuggerStepThrough]
    [WebServiceBinding(Name = "BasicHttpBinding_IPaymentService", Namespace = "http://tempuri.org/")]
    [GeneratedCode("wsdl", "4.6.1055.0")]
    public class URAPaymentServices : SoapHttpClientProtocol
    {
        private SendOrPostCallback GetTaxHeadAssessmentAmountOperationCompleted;
        private SendOrPostCallback GetAssessmentAmountOperationCompleted;
        private SendOrPostCallback CheckStampDutyStatusOperationCompleted;
        private SendOrPostCallback CheckPRNStatusOperationCompleted;
        private SendOrPostCallback GetPRNOperationCompleted;
        private SendOrPostCallback GetPRNAIMSOperationCompleted;
        private SendOrPostCallback GetEPSPRNOperationCompleted;
        private SendOrPostCallback GetEpsTicketDetailOperationCompleted;
        private SendOrPostCallback CheckPRNStatusPythonOperationCompleted;
        private SendOrPostCallback GetURABankAccountDetailsOperationCompleted;
        private SendOrPostCallback GetClientRegistrationOperationCompleted;
        private SendOrPostCallback UpdateBankOperationCompleted;
        private SendOrPostCallback GetPRN_Foreign_CurrencyOperationCompleted;
        private SendOrPostCallback CheckTaxClearanceStatusOperationCompleted;
        private SendOrPostCallback CancelPRNOperationCompleted;
        private SendOrPostCallback GetTaxHeadCodeDetailOperationCompleted;

        public URAPaymentServices()
        {
            Url = ConfigurationManager.AppSettings["MDAPayment"];
        }

        public event GetTaxHeadAssessmentAmountCompletedEventHandler GetTaxHeadAssessmentAmountCompleted;

        public event GetAssessmentAmountCompletedEventHandler GetAssessmentAmountCompleted;

        public event CheckStampDutyStatusCompletedEventHandler CheckStampDutyStatusCompleted;

        public event CheckPRNStatusCompletedEventHandler CheckPRNStatusCompleted;

        public event GetPRNCompletedEventHandler GetPRNCompleted;

        public event GetPRNAIMSCompletedEventHandler GetPRNAIMSCompleted;

        public event GetEPSPRNCompletedEventHandler GetEPSPRNCompleted;

        public event GetEpsTicketDetailCompletedEventHandler GetEpsTicketDetailCompleted;

        public event CheckPRNStatusPythonCompletedEventHandler CheckPRNStatusPythonCompleted;

        public event GetURABankAccountDetailsCompletedEventHandler GetURABankAccountDetailsCompleted;

        public event GetClientRegistrationCompletedEventHandler GetClientRegistrationCompleted;

        public event UpdateBankCompletedEventHandler UpdateBankCompleted;

        public event GetPRN_Foreign_CurrencyCompletedEventHandler GetPRN_Foreign_CurrencyCompleted;

        public event CheckTaxClearanceStatusCompletedEventHandler CheckTaxClearanceStatusCompleted;

        public event CancelPRNCompletedEventHandler CancelPRNCompleted;

        public event GetTaxHeadCodeDetailCompletedEventHandler GetTaxHeadCodeDetailCompleted;

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetTaxHeadAssessmentAmount", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public TaxDetailContractTaxDetail GetTaxHeadAssessmentAmount(
          [XmlElement(IsNullable = true)] string TaxHeadCode,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (TaxDetailContractTaxDetail)Invoke("GetTaxHeadAssessmentAmount", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetTaxHeadAssessmentAmount(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetTaxHeadAssessmentAmount", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public TaxDetailContractTaxDetail EndGetTaxHeadAssessmentAmount(
          IAsyncResult asyncResult)
        {
            return (TaxDetailContractTaxDetail)EndInvoke(asyncResult)[0];
        }

        public void GetTaxHeadAssessmentAmountAsync(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetTaxHeadAssessmentAmountAsync(TaxHeadCode, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetTaxHeadAssessmentAmountAsync(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetTaxHeadAssessmentAmountOperationCompleted == null)
                GetTaxHeadAssessmentAmountOperationCompleted = new SendOrPostCallback(OnGetTaxHeadAssessmentAmountOperationCompleted);
            InvokeAsync("GetTaxHeadAssessmentAmount", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetTaxHeadAssessmentAmountOperationCompleted, userState);
        }

        private void OnGetTaxHeadAssessmentAmountOperationCompleted(object arg)
        {
            if (GetTaxHeadAssessmentAmountCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetTaxHeadAssessmentAmountCompleted((object)this, new GetTaxHeadAssessmentAmountCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetAssessmentAmount", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlArrayItem(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts")]
        [return: XmlArray(IsNullable = true)]
        public AssessmentDataContractNTRAssessment[] GetAssessmentAmount(
          [XmlArray(IsNullable = true), XmlArrayItem(Namespace = "http://schemas.datacontract.org/2004/07/URAPaymentGateway.DataContracts")] GetAssessmentDataContractGetNTRAssessment[] ntrRequest,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (AssessmentDataContractNTRAssessment[])Invoke("GetAssessmentAmount", new object[4]
      {
        (object) ntrRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetAssessmentAmount(
          GetAssessmentDataContractGetNTRAssessment[] ntrRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetAssessmentAmount", new object[4]
      {
        (object) ntrRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public AssessmentDataContractNTRAssessment[] EndGetAssessmentAmount(
          IAsyncResult asyncResult)
        {
            return (AssessmentDataContractNTRAssessment[])EndInvoke(asyncResult)[0];
        }

        public void GetAssessmentAmountAsync(
          GetAssessmentDataContractGetNTRAssessment[] ntrRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetAssessmentAmountAsync(ntrRequest, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetAssessmentAmountAsync(
          GetAssessmentDataContractGetNTRAssessment[] ntrRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetAssessmentAmountOperationCompleted == null)
                GetAssessmentAmountOperationCompleted = new SendOrPostCallback(OnGetAssessmentAmountOperationCompleted);
            InvokeAsync("GetAssessmentAmount", new object[4]
      {
        (object) ntrRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetAssessmentAmountOperationCompleted, userState);
        }

        private void OnGetAssessmentAmountOperationCompleted(object arg)
        {
            if (GetAssessmentAmountCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetAssessmentAmountCompleted((object)this, new GetAssessmentAmountCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/CheckStampDutyStatus", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public StampDutyStatusContractStampDutyTinStatus CheckStampDutyStatus(
          [XmlElement(IsNullable = true)] string TIN,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (StampDutyStatusContractStampDutyTinStatus)Invoke("CheckStampDutyStatus", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginCheckStampDutyStatus(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("CheckStampDutyStatus", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public StampDutyStatusContractStampDutyTinStatus EndCheckStampDutyStatus(
          IAsyncResult asyncResult)
        {
            return (StampDutyStatusContractStampDutyTinStatus)EndInvoke(asyncResult)[0];
        }

        public void CheckStampDutyStatusAsync(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            CheckStampDutyStatusAsync(TIN, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void CheckStampDutyStatusAsync(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (CheckStampDutyStatusOperationCompleted == null)
                CheckStampDutyStatusOperationCompleted = new SendOrPostCallback(OnCheckStampDutyStatusOperationCompleted);
            InvokeAsync("CheckStampDutyStatus", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, CheckStampDutyStatusOperationCompleted, userState);
        }

        private void OnCheckStampDutyStatusOperationCompleted(object arg)
        {
            if (CheckStampDutyStatusCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            CheckStampDutyStatusCompleted((object)this, new CheckStampDutyStatusCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/CheckPRNStatus", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public PRNStatusDataContractPRNStatus CheckPRNStatus(
          [XmlElement(IsNullable = true)] string strPRN,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (PRNStatusDataContractPRNStatus)Invoke("CheckPRNStatus", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginCheckPRNStatus(
          string strPRN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("CheckPRNStatus", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public PRNStatusDataContractPRNStatus EndCheckPRNStatus(
          IAsyncResult asyncResult)
        {
            return (PRNStatusDataContractPRNStatus)EndInvoke(asyncResult)[0];
        }

        public void CheckPRNStatusAsync(
          string strPRN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            CheckPRNStatusAsync(strPRN, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void CheckPRNStatusAsync(
          string strPRN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (CheckPRNStatusOperationCompleted == null)
                CheckPRNStatusOperationCompleted = new SendOrPostCallback(OnCheckPRNStatusOperationCompleted);
            InvokeAsync("CheckPRNStatus", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, CheckPRNStatusOperationCompleted, userState);
        }

        private void OnCheckPRNStatusOperationCompleted(object arg)
        {
            if (CheckPRNStatusCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            CheckPRNStatusCompleted((object)this, new CheckPRNStatusCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetPRN", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail GetPRN(
          [XmlElement(IsNullable = true)] PmtRegistrationDataContractPaymentRegistration PRNRequest,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)Invoke("GetPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetPRN(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail EndGetPRN(
          IAsyncResult asyncResult)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)EndInvoke(asyncResult)[0];
        }

        public void GetPRNAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetPRNAsync(PRNRequest, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetPRNAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetPRNOperationCompleted == null)
                GetPRNOperationCompleted = new SendOrPostCallback(OnGetPRNOperationCompleted);
            InvokeAsync("GetPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetPRNOperationCompleted, userState);
        }

        private void OnGetPRNOperationCompleted(object arg)
        {
            if (GetPRNCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetPRNCompleted((object)this, new GetPRNCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetPRNAIMS", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail GetPRNAIMS(
          [XmlElement(IsNullable = true)] PmtRegistrationDataContractPaymentRegistration PRNRequest,
          [XmlElement(IsNullable = true)] string concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)Invoke("GetPRNAIMS", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetPRNAIMS(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetPRNAIMS", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail EndGetPRNAIMS(
          IAsyncResult asyncResult)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)EndInvoke(asyncResult)[0];
        }

        public void GetPRNAIMSAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetPRNAIMSAsync(PRNRequest, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetPRNAIMSAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetPRNAIMSOperationCompleted == null)
                GetPRNAIMSOperationCompleted = new SendOrPostCallback(OnGetPRNAIMSOperationCompleted);
            InvokeAsync("GetPRNAIMS", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetPRNAIMSOperationCompleted, userState);
        }

        private void OnGetPRNAIMSOperationCompleted(object arg)
        {
            if (GetPRNAIMSCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetPRNAIMSCompleted((object)this, new GetPRNAIMSCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetEPSPRN", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public EPSPRNResponseDataContractEPSPRNResponse GetEPSPRN(
          [XmlElement(IsNullable = true)] EPSPRNRequestDataContractEPSPRNRequest PRNRequest,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (EPSPRNResponseDataContractEPSPRNResponse)Invoke("GetEPSPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetEPSPRN(
          EPSPRNRequestDataContractEPSPRNRequest PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetEPSPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public EPSPRNResponseDataContractEPSPRNResponse EndGetEPSPRN(
          IAsyncResult asyncResult)
        {
            return (EPSPRNResponseDataContractEPSPRNResponse)EndInvoke(asyncResult)[0];
        }

        public void GetEPSPRNAsync(
          EPSPRNRequestDataContractEPSPRNRequest PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetEPSPRNAsync(PRNRequest, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetEPSPRNAsync(
          EPSPRNRequestDataContractEPSPRNRequest PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetEPSPRNOperationCompleted == null)
                GetEPSPRNOperationCompleted = new SendOrPostCallback(OnGetEPSPRNOperationCompleted);
            InvokeAsync("GetEPSPRN", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetEPSPRNOperationCompleted, userState);
        }

        private void OnGetEPSPRNOperationCompleted(object arg)
        {
            if (GetEPSPRNCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetEPSPRNCompleted((object)this, new GetEPSPRNCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetEpsTicketDetail", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public EPSPRNRequestDataContractEPSPRNRequest GetEpsTicketDetail(
          [XmlElement(IsNullable = true)] string TicketNo,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (EPSPRNRequestDataContractEPSPRNRequest)Invoke("GetEpsTicketDetail", new object[4]
      {
        (object) TicketNo,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetEpsTicketDetail(
          string TicketNo,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetEpsTicketDetail", new object[4]
      {
        (object) TicketNo,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public EPSPRNRequestDataContractEPSPRNRequest EndGetEpsTicketDetail(
          IAsyncResult asyncResult)
        {
            return (EPSPRNRequestDataContractEPSPRNRequest)EndInvoke(asyncResult)[0];
        }

        public void GetEpsTicketDetailAsync(
          string TicketNo,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetEpsTicketDetailAsync(TicketNo, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetEpsTicketDetailAsync(
          string TicketNo,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetEpsTicketDetailOperationCompleted == null)
                GetEpsTicketDetailOperationCompleted = new SendOrPostCallback(OnGetEpsTicketDetailOperationCompleted);
            InvokeAsync("GetEpsTicketDetail", new object[4]
      {
        (object) TicketNo,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetEpsTicketDetailOperationCompleted, userState);
        }

        private void OnGetEpsTicketDetailOperationCompleted(object arg)
        {
            if (GetEpsTicketDetailCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetEpsTicketDetailCompleted((object)this, new GetEpsTicketDetailCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/CheckPRNStatusPython", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public PRNStatusDataContractPRNStatus CheckPRNStatusPython(
          [XmlElement(IsNullable = true)] string strPRN,
          [XmlElement(IsNullable = true)] string concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (PRNStatusDataContractPRNStatus)Invoke("CheckPRNStatusPython", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginCheckPRNStatusPython(
          string strPRN,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("CheckPRNStatusPython", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public PRNStatusDataContractPRNStatus EndCheckPRNStatusPython(
          IAsyncResult asyncResult)
        {
            return (PRNStatusDataContractPRNStatus)EndInvoke(asyncResult)[0];
        }

        public void CheckPRNStatusPythonAsync(
          string strPRN,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            CheckPRNStatusPythonAsync(strPRN, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void CheckPRNStatusPythonAsync(
          string strPRN,
          string concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (CheckPRNStatusPythonOperationCompleted == null)
                CheckPRNStatusPythonOperationCompleted = new SendOrPostCallback(OnCheckPRNStatusPythonOperationCompleted);
            InvokeAsync("CheckPRNStatusPython", new object[4]
      {
        (object) strPRN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, CheckPRNStatusPythonOperationCompleted, userState);
        }

        private void OnCheckPRNStatusPythonOperationCompleted(object arg)
        {
            if (CheckPRNStatusPythonCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            CheckPRNStatusPythonCompleted((object)this, new CheckPRNStatusPythonCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetURABankAccountDetails", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public BankAccountDetailsContractBankAccountDetails GetURABankAccountDetails(
          [XmlElement(IsNullable = true)] string BankCode,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (BankAccountDetailsContractBankAccountDetails)Invoke("GetURABankAccountDetails", new object[4]
      {
        (object) BankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetURABankAccountDetails(
          string BankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetURABankAccountDetails", new object[4]
      {
        (object) BankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public BankAccountDetailsContractBankAccountDetails EndGetURABankAccountDetails(
          IAsyncResult asyncResult)
        {
            return (BankAccountDetailsContractBankAccountDetails)EndInvoke(asyncResult)[0];
        }

        public void GetURABankAccountDetailsAsync(
          string BankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetURABankAccountDetailsAsync(BankCode, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetURABankAccountDetailsAsync(
          string BankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetURABankAccountDetailsOperationCompleted == null)
                GetURABankAccountDetailsOperationCompleted = new SendOrPostCallback(OnGetURABankAccountDetailsOperationCompleted);
            InvokeAsync("GetURABankAccountDetails", new object[4]
      {
        (object) BankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetURABankAccountDetailsOperationCompleted, userState);
        }

        private void OnGetURABankAccountDetailsOperationCompleted(object arg)
        {
            if (GetURABankAccountDetailsCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetURABankAccountDetailsCompleted((object)this, new GetURABankAccountDetailsCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetClientRegistration", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public ClientRegistration GetClientRegistration(
          [XmlElement(IsNullable = true)] string TIN,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (ClientRegistration)Invoke("GetClientRegistration", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetClientRegistration(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetClientRegistration", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public ClientRegistration EndGetClientRegistration(IAsyncResult asyncResult)
        {
            return (ClientRegistration)EndInvoke(asyncResult)[0];
        }

        public void GetClientRegistrationAsync(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetClientRegistrationAsync(TIN, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetClientRegistrationAsync(
          string TIN,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetClientRegistrationOperationCompleted == null)
                GetClientRegistrationOperationCompleted = new SendOrPostCallback(OnGetClientRegistrationOperationCompleted);
            InvokeAsync("GetClientRegistration", new object[4]
      {
        (object) TIN,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetClientRegistrationOperationCompleted, userState);
        }

        private void OnGetClientRegistrationOperationCompleted(object arg)
        {
            if (GetClientRegistrationCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetClientRegistrationCompleted((object)this, new GetClientRegistrationCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/UpdateBank", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public UpdateBankResponse UpdateBank(
          [XmlElement(IsNullable = true)] string prnData,
          [XmlElement(IsNullable = true)] string bankCode,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (UpdateBankResponse)Invoke("UpdateBank", new object[5]
      {
        (object) prnData,
        (object) bankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginUpdateBank(
          string prnData,
          string bankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("UpdateBank", new object[5]
      {
        (object) prnData,
        (object) bankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public UpdateBankResponse EndUpdateBank(IAsyncResult asyncResult)
        {
            return (UpdateBankResponse)EndInvoke(asyncResult)[0];
        }

        public void UpdateBankAsync(
          string prnData,
          string bankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            UpdateBankAsync(prnData, bankCode, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void UpdateBankAsync(
          string prnData,
          string bankCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (UpdateBankOperationCompleted == null)
                UpdateBankOperationCompleted = new SendOrPostCallback(OnUpdateBankOperationCompleted);
            InvokeAsync("UpdateBank", new object[5]
      {
        (object) prnData,
        (object) bankCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, UpdateBankOperationCompleted, userState);
        }

        private void OnUpdateBankOperationCompleted(object arg)
        {
            if (UpdateBankCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            UpdateBankCompleted((object)this, new UpdateBankCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetPRN_Foreign_Currency", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail GetPRN_Foreign_Currency(
          [XmlElement(IsNullable = true)] PmtRegistrationDataContractPaymentRegistration PRNRequest,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string concatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)Invoke("GetPRN_Foreign_Currency", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) concatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetPRN_Foreign_Currency(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string concatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetPRN_Foreign_Currency", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) concatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public PaymentRegistrationDetailDataContractPaymentRegistrationDetail EndGetPRN_Foreign_Currency(
          IAsyncResult asyncResult)
        {
            return (PaymentRegistrationDetailDataContractPaymentRegistrationDetail)EndInvoke(asyncResult)[0];
        }

        public void GetPRN_Foreign_CurrencyAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string concatenatedUsernamePassword,
          string userName)
        {
            GetPRN_Foreign_CurrencyAsync(PRNRequest, concatenatedUsernamePasswordSignature, concatenatedUsernamePassword, userName, (object)null);
        }

        public void GetPRN_Foreign_CurrencyAsync(
          PmtRegistrationDataContractPaymentRegistration PRNRequest,
          byte[] concatenatedUsernamePasswordSignature,
          string concatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetPRN_Foreign_CurrencyOperationCompleted == null)
                GetPRN_Foreign_CurrencyOperationCompleted = new SendOrPostCallback(OnGetPRN_Foreign_CurrencyOperationCompleted);
            InvokeAsync("GetPRN_Foreign_Currency", new object[4]
      {
        (object) PRNRequest,
        (object) concatenatedUsernamePasswordSignature,
        (object) concatenatedUsernamePassword,
        (object) userName
      }, GetPRN_Foreign_CurrencyOperationCompleted, userState);
        }

        private void OnGetPRN_Foreign_CurrencyOperationCompleted(object arg)
        {
            if (GetPRN_Foreign_CurrencyCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetPRN_Foreign_CurrencyCompleted((object)this, new GetPRN_Foreign_CurrencyCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/CheckTaxClearanceStatus", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public TaxClearanceStatusDataContractTaxClearanceStatus CheckTaxClearanceStatus(
          [XmlElement(IsNullable = true)] string certificateNumber,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (TaxClearanceStatusDataContractTaxClearanceStatus)Invoke("CheckTaxClearanceStatus", new object[4]
      {
        (object) certificateNumber,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginCheckTaxClearanceStatus(
          string certificateNumber,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("CheckTaxClearanceStatus", new object[4]
      {
        (object) certificateNumber,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public TaxClearanceStatusDataContractTaxClearanceStatus EndCheckTaxClearanceStatus(
          IAsyncResult asyncResult)
        {
            return (TaxClearanceStatusDataContractTaxClearanceStatus)EndInvoke(asyncResult)[0];
        }

        public void CheckTaxClearanceStatusAsync(
          string certificateNumber,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            CheckTaxClearanceStatusAsync(certificateNumber, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void CheckTaxClearanceStatusAsync(
          string certificateNumber,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (CheckTaxClearanceStatusOperationCompleted == null)
                CheckTaxClearanceStatusOperationCompleted = new SendOrPostCallback(OnCheckTaxClearanceStatusOperationCompleted);
            InvokeAsync("CheckTaxClearanceStatus", new object[4]
      {
        (object) certificateNumber,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, CheckTaxClearanceStatusOperationCompleted, userState);
        }

        private void OnCheckTaxClearanceStatusOperationCompleted(object arg)
        {
            if (CheckTaxClearanceStatusCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            CheckTaxClearanceStatusCompleted((object)this, new CheckTaxClearanceStatusCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/CancelPRN", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public CancelPRNResponse CancelPRN(
          [XmlElement(IsNullable = true)] string prn,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (CancelPRNResponse)Invoke("CancelPRN", new object[4]
      {
        (object) prn,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginCancelPRN(
          string prn,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("CancelPRN", new object[4]
      {
        (object) prn,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public CancelPRNResponse EndCancelPRN(IAsyncResult asyncResult)
        {
            return (CancelPRNResponse)EndInvoke(asyncResult)[0];
        }

        public void CancelPRNAsync(
          string prn,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            CancelPRNAsync(prn, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void CancelPRNAsync(
          string prn,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (CancelPRNOperationCompleted == null)
                CancelPRNOperationCompleted = new SendOrPostCallback(OnCancelPRNOperationCompleted);
            InvokeAsync("CancelPRN", new object[4]
      {
        (object) prn,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, CancelPRNOperationCompleted, userState);
        }

        private void OnCancelPRNOperationCompleted(object arg)
        {
            if (CancelPRNCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            CancelPRNCompleted((object)this, new CancelPRNCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        [SoapDocumentMethod("http://tempuri.org/IPaymentService/GetTaxHeadCodeDetail", ParameterStyle = SoapParameterStyle.Wrapped, RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal)]
        [return: XmlElement(IsNullable = true)]
        public TaxCodeDataContractTaxCodeData GetTaxHeadCodeDetail(
          [XmlElement(IsNullable = true)] string TaxHeadCode,
          [XmlElement(DataType = "base64Binary", IsNullable = true)] byte[] concatenatedUsernamePasswordSignature,
          [XmlElement(IsNullable = true)] string encryptedConcatenatedUsernamePassword,
          [XmlElement(IsNullable = true)] string userName)
        {
            return (TaxCodeDataContractTaxCodeData)Invoke("GetTaxHeadCodeDetail", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      })[0];
        }

        public IAsyncResult BeginGetTaxHeadCodeDetail(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          AsyncCallback callback,
          object asyncState)
        {
            return BeginInvoke("GetTaxHeadCodeDetail", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, callback, asyncState);
        }

        public TaxCodeDataContractTaxCodeData EndGetTaxHeadCodeDetail(
          IAsyncResult asyncResult)
        {
            return (TaxCodeDataContractTaxCodeData)EndInvoke(asyncResult)[0];
        }

        public void GetTaxHeadCodeDetailAsync(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName)
        {
            GetTaxHeadCodeDetailAsync(TaxHeadCode, concatenatedUsernamePasswordSignature, encryptedConcatenatedUsernamePassword, userName, (object)null);
        }

        public void GetTaxHeadCodeDetailAsync(
          string TaxHeadCode,
          byte[] concatenatedUsernamePasswordSignature,
          string encryptedConcatenatedUsernamePassword,
          string userName,
          object userState)
        {
            if (GetTaxHeadCodeDetailOperationCompleted == null)
                GetTaxHeadCodeDetailOperationCompleted = new SendOrPostCallback(OnGetTaxHeadCodeDetailOperationCompleted);
            InvokeAsync("GetTaxHeadCodeDetail", new object[4]
      {
        (object) TaxHeadCode,
        (object) concatenatedUsernamePasswordSignature,
        (object) encryptedConcatenatedUsernamePassword,
        (object) userName
      }, GetTaxHeadCodeDetailOperationCompleted, userState);
        }

        private void OnGetTaxHeadCodeDetailOperationCompleted(object arg)
        {
            if (GetTaxHeadCodeDetailCompleted == null)
                return;
            InvokeCompletedEventArgs completedEventArgs = (InvokeCompletedEventArgs)arg;
            GetTaxHeadCodeDetailCompleted((object)this, new GetTaxHeadCodeDetailCompletedEventArgs(completedEventArgs.Results, completedEventArgs.Error, completedEventArgs.Cancelled, completedEventArgs.UserState));
        }

        public new void CancelAsync(object userState)
        {
            base.CancelAsync(userState);
        }
    }

}

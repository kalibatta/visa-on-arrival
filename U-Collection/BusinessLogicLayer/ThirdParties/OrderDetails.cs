using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace U_Collection.BusinessLogicLayer.ThirdParties
{


    public enum Result
    {
        FAILURE = 1,
        PENDING = 2,
        SUCCESS = 3,
        UNKNOWN = 4,
        ERROR = 5,
    }

    public class RetriveOrderSuccess
    {
        public string amount { get; set; }
        public string creationTime { get; set; }
        public string currency { get; set; }
        public Customer customer { get; set; }
        public string description { get; set; }
        public Device device { get; set; }
        public string id { get; set; }
        public string merchant { get; set; }
        public string result { get; set; }
        public Risk risk { get; set; }
        public Sourceoffunds sourceOfFunds { get; set; }
        public string status { get; set; }
        public string taxAmount { get; set; }
        public string taxRegistrationId { get; set; }
        public string totalAuthorizedAmount { get; set; }
        public string totalCapturedAmount { get; set; }
        public string totalRefundedAmount { get; set; }
        public Transaction[] transaction { get; set; }
    }

    public class Customer
    {
        public string firstName { get; set; }
    }

    public class Device
    {
        public string browser { get; set; }
        public string ipAddress { get; set; }
    }

    public class Risk
    {
        public Response response { get; set; }
    }

    public class Response
    {
        public string gatewayCode { get; set; }
        public Review review { get; set; }
        public Rule[] rule { get; set; }
    }

    public class Review
    {
        public string decision { get; set; }
    }

    public class Rule
    {
        public string data { get; set; }
        public string name { get; set; }
        public string recommendation { get; set; }
        public string type { get; set; }
    }

    public class Sourceoffunds
    {
        public Provided provided { get; set; }
        public string type { get; set; }
    }

    public class Provided
    {
        public Card card { get; set; }
    }

    public class Card
    {
        public string brand { get; set; }
        public Expiry expiry { get; set; }
        public string fundingMethod { get; set; }
        public string nameOnCard { get; set; }
        public string number { get; set; }
        public string scheme { get; set; }
    }

    public class Expiry
    {
        public string month { get; set; }
        public string year { get; set; }
    }

    public class Transaction
    {
        public _3Dsecure _3DSecure { get; set; }
        public string _3DSecureId { get; set; }
        public Authorizationresponse authorizationResponse { get; set; }
        public Customer1 customer { get; set; }
        public Device1 device { get; set; }
        public string gatewayEntryPostring { get; set; }
        public string merchant { get; set; }
        public Order order { get; set; }
        public Response1 response { get; set; }
        public string result { get; set; }
        public Risk1 risk { get; set; }
        public Sourceoffunds1 sourceOfFunds { get; set; }
        public string timeOfRecord { get; set; }
        public Transaction1 transaction { get; set; }
        public string version { get; set; }
    }

    public class _3Dsecure
    {
        public string acsEci { get; set; }
        public string authenticationStatus { get; set; }
        public string authenticationToken { get; set; }
        public string enrollmentStatus { get; set; }
        public string xid { get; set; }
    }

    public class Authorizationresponse
    {
        public string cardSecurityCodeError { get; set; }
        public string commercialCardIndicator { get; set; }
        public string date { get; set; }
        public string financialNetworkCode { get; set; }
        public string posData { get; set; }
        public string posEntryMode { get; set; }
        public string processingCode { get; set; }
        public string responseCode { get; set; }
        public string stan { get; set; }
        public string time { get; set; }
        public string transactionIdentifier { get; set; }
    }

    public class Customer1
    {
        public string firstName { get; set; }
    }

    public class Device1
    {
        public string browser { get; set; }
        public string ipAddress { get; set; }
    }

    public class Order
    {
        public string amount { get; set; }
        public string creationTime { get; set; }
        public string currency { get; set; }
        public string description { get; set; }
        public string id { get; set; }
        public string status { get; set; }
        public string taxAmount { get; set; }
        public string taxRegistrationId { get; set; }
        public string totalAuthorizedAmount { get; set; }
        public string totalCapturedAmount { get; set; }
        public string totalRefundedAmount { get; set; }
    }

    public class Response1
    {
        public string acquirerCode { get; set; }
        public string acquirerMessage { get; set; }
        public Cardsecuritycode cardSecurityCode { get; set; }
        public string gatewayCode { get; set; }
    }

    public class Cardsecuritycode
    {
        public string acquirerCode { get; set; }
        public string gatewayCode { get; set; }
    }

    public class Risk1
    {
        public Response2 response { get; set; }
    }

    public class Response2
    {
        public string gatewayCode { get; set; }
        public Review1 review { get; set; }
        public Rule1[] rule { get; set; }
    }

    public class Review1
    {
        public string decision { get; set; }
    }

    public class Rule1
    {
        public string data { get; set; }
        public string name { get; set; }
        public string recommendation { get; set; }
        public string type { get; set; }
    }

    public class Sourceoffunds1
    {
        public Provided1 provided { get; set; }
        public string type { get; set; }
    }

    public class Provided1
    {
        public Card1 card { get; set; }
    }

    public class Card1
    {
        public string brand { get; set; }
        public Expiry1 expiry { get; set; }
        public string fundingMethod { get; set; }
        public string nameOnCard { get; set; }
        public string number { get; set; }
        public string scheme { get; set; }
    }

    public class Expiry1
    {
        public string month { get; set; }
        public string year { get; set; }
    }

    public class Transaction1
    {
        public Acquirer acquirer { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string frequency { get; set; }
        public string id { get; set; }
        public string receipt { get; set; }
        public string source { get; set; }
        public string taxAmount { get; set; }
        public string terminal { get; set; }
        public string type { get; set; }
        public string authorizationCode { get; set; }
    }

    public class Acquirer
    {
        public string batch { get; set; }
        public string date { get; set; }
        public string id { get; set; }
        public string merchantId { get; set; }
        public string settlementDate { get; set; }
        public string timeZone { get; set; }
        public string transactionId { get; set; }
    }


    public class RetriveOrderError
    {
        public Error error { get; set; }

        public string result { get; set; }
    }


    public class Error
    {
        public string cause { get; set; }

        public string explanation { get; set; }
    }

     
}
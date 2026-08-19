namespace MortgagePlatform.Modules.Mortgages.Domain;

public enum MortgageApplicationStatus
{
    Draft,
    Submitted,
    InReview,
    AwaitingCustomerInformation,
    Accepted,
    Rejected
}
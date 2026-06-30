namespace MovieApi.Contracts.Contracts
{
    public interface IPaginationMetaData
    {

    int TotalItemCount { get; set; }
    int TotalPageCount { get; set; }
    int PageSize { get; set; }
    int CurrentPage { get; set; }

    }
}
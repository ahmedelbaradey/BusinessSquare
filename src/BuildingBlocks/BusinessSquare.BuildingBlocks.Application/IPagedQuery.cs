namespace BusinessSquare.BuildingBlocks.Application;

public interface IPagedQuery
{
    int Page { get; }
    int PageSize { get; }
    string? Search { get; }
}

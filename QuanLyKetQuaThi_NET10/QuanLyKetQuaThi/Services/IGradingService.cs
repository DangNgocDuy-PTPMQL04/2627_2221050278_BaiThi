namespace QuanLyKetQuaThi.Services;

public interface IGradingService
{
    (decimal TotalScore, string Result) Calculate(decimal theory, decimal practice);
}

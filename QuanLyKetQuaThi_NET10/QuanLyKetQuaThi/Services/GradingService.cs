using Microsoft.Extensions.Options;

namespace QuanLyKetQuaThi.Services;

public class GradingService(IOptions<GradingOptions> options) : IGradingService
{
    private readonly GradingOptions _options = options.Value;

    public (decimal TotalScore, string Result) Calculate(decimal theory, decimal practice)
    {
        var weightTotal = _options.TheoryWeight + _options.PracticeWeight;
        if (weightTotal <= 0)
            throw new InvalidOperationException("Tổng trọng số điểm phải lớn hơn 0.");

        var total = (theory * _options.TheoryWeight +
                     practice * _options.PracticeWeight) / weightTotal;

        total = Math.Round(total, 2, MidpointRounding.AwayFromZero);
        return (total, total >= _options.PassScore ? "Đạt" : "Chưa đạt");
    }
}

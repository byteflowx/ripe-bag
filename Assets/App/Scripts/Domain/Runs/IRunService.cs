using App.Scripts.Domain.Items;
using R3;

namespace App.Scripts.Domain.Runs
{
    public interface IRunService
    {
        Run Current { get; }
        Observable<Run> Started { get; }

        void StartNew(bool withTutorialOffers);
        bool TryBuy(ItemDefinition item, out DayReport report);
        bool TryWait(out DayReport report);
        bool TrySell(int uid, out SaleReport report);
    }
}

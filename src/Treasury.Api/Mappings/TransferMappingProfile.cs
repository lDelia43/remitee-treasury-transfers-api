using AutoMapper;
using Treasury.Contracts.Transfers.CreateTransfer;
using Treasury.Domain.AggregateModels.LedgerTransactionAggregate;

namespace Treasury.Api.Mappings;

public class TransferMappingProfile : Profile
{
    public TransferMappingProfile()
    {
        CreateMap<LedgerTransaction, CreateTransferResponse>()
            .ForCtorParam(nameof(CreateTransferResponse.Status), o => o.MapFrom(t => t.Status.ToString().ToUpperInvariant()))
            .ForCtorParam(nameof(CreateTransferResponse.AmountDebited), o => o.MapFrom(t => t.AmountDebited.Amount))
            .ForCtorParam(nameof(CreateTransferResponse.AmountCredited), o => o.MapFrom(t => t.AmountCredited.Amount));
    }
}

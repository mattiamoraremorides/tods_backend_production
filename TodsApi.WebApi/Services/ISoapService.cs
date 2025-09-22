using TodsApi.WebApi.DTOs;
using TodsApi.WebApi.Responses;

namespace TodsApi.WebApi.Services;

public interface ISoapService
{ 
    Task<GetDescriptionForPDAResponse> GetDescriptionOperationForPDSAsync(GetDescriptionForPDADto dto);
    Task<GetTypeOperationPDAResponse> GetTypeOperationPDAAsync(GetTypeOperationPDADto dto);
    Task<StartActivityResponse> StartActivityAsync(StartActivityDto dto);
    Task<EndActivityResponse> EndActivityAsync(EndActivityDto dto);
    Task<ProductionResponse> ProductionAsync(ProductionDto dto);
    Task<ChangeGroupResponse> ChangeGroupAsync(ChangeGroupDto dto);
    Task<OperationStateResponse> OperationStateAsync(OperationStateDto dto);
    Task<PauseProductionResponse> PauseProductionAsync(PauseProductionDto dto);
    Task<EasyConfigurationResponse> EasyConfigurationAsync(EasyConfigurationDto dto);
}
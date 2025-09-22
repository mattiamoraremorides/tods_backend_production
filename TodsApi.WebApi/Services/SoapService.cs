using System.Text;
using System.Xml.Linq;
using TodsApi.WebApi.DTOs;
using TodsApi.WebApi.Responses;

namespace TodsApi.WebApi.Services;

public class SoapService : ISoapService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly string _baseUrl;

    public SoapService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _baseUrl = _configuration.GetValue<string>("SoapService:BaseUrl") ?? "";
    }

    public async Task<GetDescriptionForPDAResponse> GetDescriptionOperationForPDSAsync(GetDescriptionForPDADto dto)
    {
        var soapRequest = CreateGetDescriptionSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseGetDescriptionSoapResponse(soapResponse);
        
        return new GetDescriptionForPDAResponse { Result = result };
    }

    public async Task<GetTypeOperationPDAResponse> GetTypeOperationPDAAsync(GetTypeOperationPDADto dto)
    {
        var soapRequest = CreateGetTypeOperationSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseGetTypeOperationSoapResponse(soapResponse);
        
        return new GetTypeOperationPDAResponse { Result = result };
    }

    public async Task<StartActivityResponse> StartActivityAsync(StartActivityDto dto)
    {
        var soapRequest = CreateStartActivitySoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseStartActivitySoapResponse(soapResponse);
        
        return new StartActivityResponse { Result = result };
    }

    public async Task<EndActivityResponse> EndActivityAsync(EndActivityDto dto)
    {
        var soapRequest = CreateEndActivitySoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseEndActivitySoapResponse(soapResponse);
        
        return new EndActivityResponse { Result = result };
    }

    public async Task<ProductionResponse> ProductionAsync(ProductionDto dto)
    {
        var soapRequest = CreateProductionSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseProductionSoapResponse(soapResponse);
        
        return new ProductionResponse { Result = result };
    }

    public async Task<ChangeGroupResponse> ChangeGroupAsync(ChangeGroupDto dto)
    {
        var soapRequest = CreateChangeGroupSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseChangeGroupSoapResponse(soapResponse);
        
        return new ChangeGroupResponse { Result = result };
    }

    public async Task<OperationStateResponse> OperationStateAsync(OperationStateDto dto)
    {
        var soapRequest = CreateOperationStateSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseOperationStateSoapResponse(soapResponse);
        
        return new OperationStateResponse { Result = result };
    }

    public async Task<PauseProductionResponse> PauseProductionAsync(PauseProductionDto dto)
    {
        var soapRequest = CreatePauseProductionSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParsePauseProductionSoapResponse(soapResponse);
        
        return new PauseProductionResponse { Result = result };
    }

    public async Task<EasyConfigurationResponse> EasyConfigurationAsync(EasyConfigurationDto dto)
    {
        var soapRequest = CreateEasyConfigurationSoapRequest(dto);
        var soapResponse = await CallSoapService(soapRequest, "/Tesar_PDA.asmx");
        var result = ParseEasyConfigurationSoapResponse(soapResponse);
        
        return new EasyConfigurationResponse { Result = result };
    }
    
    private async Task<string> CallSoapService(string soapRequest, string endpoint)
    {
        var content = new StringContent(soapRequest, Encoding.UTF8, "application/soap+xml");
        content.Headers.Add("charset", "utf-8");
        
        var fullUrl = $"{_baseUrl}{endpoint}";
        var response = await _httpClient.PostAsync(fullUrl, content);
        response.EnsureSuccessStatusCode();
        
        return await response.Content.ReadAsStringAsync();
    }
    
    private string CreateGetDescriptionSoapRequest(GetDescriptionForPDADto dto)
    {
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <GetDescrizioneOperazionePerPDA xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                    </GetDescrizioneOperazionePerPDA>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseGetDescriptionSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "GetDescrizioneOperazionePerPDAResponse")
                ?.Element(tesar + "GetDescrizioneOperazionePerPDAResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    
    
    private string CreateGetTypeOperationSoapRequest(GetTypeOperationPDADto dto)
    {
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <GetTipoOperazionePDA xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                    </GetTipoOperazionePDA>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseGetTypeOperationSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "GetTipoOperazionePDAResponse")
                ?.Element(tesar + "GetTipoOperazionePDAResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateStartActivitySoapRequest(StartActivityDto dto)
    {
        var isBatchRequest = dto.IsBatchRequest?.ToString().ToLower() ?? "false";
        var dataOra = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
              <soap12:Body>
                <InizioAttivita xmlns=""http://tesar/"">
                  <Id_PDA>{dto.IdPDA}</Id_PDA>
                  <Data_Ora>{dataOra}</Data_Ora>
                  <N_Badge>{dto.NBadge}</N_Badge>
                  <isBatchRequest>{isBatchRequest}</isBatchRequest>
                </InizioAttivita>
              </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseStartActivitySoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "InizioAttivitaResponse")
                ?.Element(tesar + "InizioAttivitaResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateEndActivitySoapRequest(EndActivityDto dto)
    {
        var isBatchRequest = dto.IsBatchRequest?.ToString().ToLower() ?? "false";
        var dataOra = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
            <soap12:Body>
                <FineAttivita xmlns=""http://tesar/"">
                    <Id_PDA>{dto.IdPDA}</Id_PDA>
                    <Data_Ora>{dataOra}</Data_Ora>
                    <N_Badge>{dto.NBadge}</N_Badge>
                    <isBatchRequest>{isBatchRequest}</isBatchRequest>
                </FineAttivita>
            </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseEndActivitySoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "FineAttivitaResponse")
                ?.Element(tesar + "FineAttivitaResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateProductionSoapRequest(ProductionDto dto)
    {
        var isBatchRequest = dto.IsBatchRequest?.ToString().ToLower() ?? "false";
        var isSuspension = dto.IsSuspension?.ToString().ToLower() ?? "false";
        var dataOra = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <Produzione xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                        <LottoPR>{dto.LottoPR}</LottoPR>
                        <Data_Ora>{dataOra}</Data_Ora>
                        <Macchina></Macchina>
                        <isBatchRequest>{isBatchRequest}</isBatchRequest>
                        <isSospensione>{isSuspension}</isSospensione>
                    </Produzione>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseProductionSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "ProduzioneResponse")
                ?.Element(tesar + "ProduzioneResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateOperationStateSoapRequest(OperationStateDto dto)
    {
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <StatoOperazione xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                        <LottoPR>{dto.LottoPR}</LottoPR>
                    </StatoOperazione>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseOperationStateSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "StatoOperazioneResponse")
                ?.Element(tesar + "StatoOperazioneResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreatePauseProductionSoapRequest(PauseProductionDto dto)
    {
        var isBatchRequest = dto.IsBatchRequest.ToString().ToLower();
        var isSuspension = dto.IsSuspension.ToString().ToLower();
        var dataOra = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <Produzione xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                        <LottoPR>{dto.LottoPR}</LottoPR>
                        <Data_Ora>{dataOra}</Data_Ora>
                        <Macchina></Macchina>
                        <isBatchRequest>{isBatchRequest}</isBatchRequest>
                        <isSospensione>{isSuspension}</isSospensione>
                    </Produzione>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParsePauseProductionSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "ProduzioneResponse")
                ?.Element(tesar + "ProduzioneResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateEasyConfigurationSoapRequest(EasyConfigurationDto dto)
    {
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <ConfigurazioneVelocePDA xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                        <CodGruppo>{dto.CodGroup}</CodGruppo>
                    </ConfigurazioneVelocePDA>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseEasyConfigurationSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "ConfigurazioneVelocePDAResponse")
                ?.Element(tesar + "ConfigurazioneVelocePDAResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }

    private string CreateChangeGroupSoapRequest(ChangeGroupDto dto)
    {
        var isBatchRequest = dto.IsBatchRequest?.ToString().ToLower() ?? "false";
        var dataOra = dto.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        
        return $@"<?xml version=""1.0"" encoding=""utf-8""?>
            <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                <soap12:Body>
                    <CambioGruppo xmlns=""http://tesar/"">
                        <Id_PDA>{dto.IdPDA}</Id_PDA>
                        <Data_Ora>{dataOra}</Data_Ora>
                        <N_Badge>{dto.NBadge}</N_Badge>
                        <CodGruppo>{dto.CodGroup}</CodGruppo>
                        <isBatchRequest>{isBatchRequest}</isBatchRequest>
                    </CambioGruppo>
                </soap12:Body>
            </soap12:Envelope>";
    }

    private string ParseChangeGroupSoapResponse(string soapResponse)
    {
        try
        {
            var xmlDoc = XDocument.Parse(soapResponse);
            var soap12 = XNamespace.Get("http://www.w3.org/2003/05/soap-envelope");
            var tesar = XNamespace.Get("http://tesar/");
            
            return xmlDoc
                .Element(soap12 + "Envelope")
                ?.Element(soap12 + "Body")
                ?.Element(tesar + "CambioGruppoResponse")
                ?.Element(tesar + "CambioGruppoResult")
                ?.Value ?? "";
        }
        catch
        {
            return "Errore durante il parsing della risposta";
        }
    }
}
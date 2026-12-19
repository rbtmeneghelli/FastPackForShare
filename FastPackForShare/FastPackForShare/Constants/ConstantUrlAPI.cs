namespace FastPackForShare.Constants;

/// <summary>
/// Link do documentação da API dos correios >> https://www.correios.com.br/atendimento/developers/arquivos/manual-para-integracao-correios-api
/// </summary>
public static class ConstantUrlAPI
{
    public const string VIACEP = "http://viacep.com.br/ws/{0}/json"; //Param >> Cep
    public const string BRASILABERTOCEP = "https://api.brasilaberto.com/v1/zipcode/{0}"; //Param >> Cep
    public const string OPENCEP = "https://opencep.com/v1/{0}"; //Param >> Cep
    public const string AWESOMECEP = "https://cep.awesomeapi.com.br/json/{0}"; //Param >> Cep

    #region SERVICES FROM IBGEAPI

    public const string IBGESTATES = "https://servicodados.ibge.gov.br/api/v1/localidades/estados";
    public const string IBGECITIES = "https://servicodados.ibge.gov.br/api/v1/localidades/estados/{0}/municipios";
    public const string KISSLOG = "https://kisslog.net/Dashboard/{0}/defaultapi"; //Param >> KissLog.ApplicationId

    #endregion

    #region SERVICES FROM BRASILAPI

    public const string BRASILAPICEP = "https://brasilapi.com.br/api/cep/v1/{0}"; //Param >> Cep
    public const string BRASILAPIBANKS = "https://brasilapi.com.br/api/banks/v1";
    public const string BRASILAPICITIES = "https://brasilapi.com.br/api/ibge/municipios/v1/{0}?providers=dados-abertos-br,gov,wikipedia"; // Param >> SiglaUF
    public const string BRASILAPIHOLIDAYS = "https://brasilapi.com.br/api/feriados/v1/{0}"; //Param >> Ano
    public const string BRASILAPIFIPETABLE = "https://brasilapi.com.br/api/fipe/marcas/v1/{0}"; // Param >> tipoVeiculo
    public const string BRASILAPICNPJ = "https://brasilapi.com.br/api/cnpj/v1/{0}"; // Param >> Cnpj

    #endregion
}
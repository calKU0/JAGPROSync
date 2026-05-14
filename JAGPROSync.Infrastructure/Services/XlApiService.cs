using cdn_api;
using JAGPROSync.Contracts.Data.Enums;
using JAGPROSync.Contracts.Models;
using JAGPROSync.Contracts.Services;
using JAGPROSync.Contracts.Settings;
using JAGPROSync.Infrastructure.Mapping;
using Microsoft.Extensions.Options;
using System.Runtime.InteropServices;

namespace JAGPROSync.Infrastructure.Services
{
    public class XlApiService : IXlApiService
    {
        [DllImport("ClaRUN.dll")]
        public static extern void AttachThreadToClarion(int _flag);
        private readonly XlApiSettings _settings;
        private int _xlSessionId = 0;
        public XlApiService(IOptions<XlApiSettings> settings)
        {
            _settings = settings.Value;
        }
        public void Login()
        {
            AttachThreadToClarion(1);

            XLLoginInfo_20251 xLLoginInfo = new XLLoginInfo_20251
            {
                Wersja = _settings.ApiVersion,
                ProgramID = _settings.ProgramName,
                Baza = _settings.Database,
                OpeIdent = _settings.Username,
                OpeHaslo = _settings.Password,
                TrybWsadowy = 1
            };

            int result = cdn_api.cdn_api.XLLogin(xLLoginInfo, ref _xlSessionId);

            if (result != 0)
            {
                throw new Exception($"Login error. Code: {result}");
            }
        }

        public void Logout()
        {
            AttachThreadToClarion(1);

            int result = cdn_api.cdn_api.XLLogout(_xlSessionId);

            if (result != 0)
            {
                throw new Exception($"Logout error. Code: {result}");
            }
        }

        public void CreateProduct(Product product)
        {
            try
            {
                AttachThreadToClarion(1);
                ManageTransaction(0);

                int productId = 0;

                XLTowarInfo_20251 xlProduct = new XLTowarInfo_20251
                {
                    Wersja = _settings.ApiVersion,
                    Kod = product.Code,
                    Nazwa = product.Name,
                    Typ = product.Type,
                    Jm = product.Unit,
                    JMCalkowita = product.SellUnit ? 1 : 0,
                    CenaSpr = product.PriceId,
                    KosztUTyp = product.CostType,
                    RozliczMag = product.WarehouseId,
                    KgoId = product.KGO,
                    FlagaVat = product.BuyVatType,
                    FlagaVatSpr = product.SellVatType,
                    Koncesja = product.Concesion ? 1 : 0,
                    Zlom = product.Scrap ? 1 : 0,
                    Kaucja = product.Deposit ? 1 : 0,
                    SKNId = product.SKNId,
                    SWW = product.SWW,
                    EAN = product.Ean,
                    Symbol = product.Catalogue,
                    MarzaMin = product.MinMargin.ToString(),
                    KosztUslugi = product.ServiceCost.ToString(),
                    Akcyza = product.Excise.ToString(),
                    Clo = product.Duty.ToString(),
                    Opis = product.Description,
                    GrupaPod = VatGroupMapper.MapInitGroupToJAGPROVat(product.BuyVatGroup).ToString(),
                    GrupaPodSpr = VatGroupMapper.MapInitGroupToJAGPROVat(product.SellVatGroup).ToString(),
                    Zrodlowa = product.InitBuyVat.ToString(),
                    ZrodlowaSpr = product.InitSellVat.ToString(),
                    FPPKod = product.FPP,
                    PCN = product.PCN,
                };

                int result = cdn_api.cdn_api.XLNowyTowar(_xlSessionId, ref productId, xlProduct);
                if (result != 0)
                    throw new Exception(CheckError(result, XlApiFunctionCode.NowyTowar));

                XLZamkniecieTowaruInfo_20251 xlCloseProduct = new XLZamkniecieTowaruInfo_20251
                {
                    Wersja = _settings.ApiVersion
                };

                result = cdn_api.cdn_api.XLZamknijTowar(productId, xlCloseProduct);
                if (result != 0)
                    throw new Exception(CheckError(result, XlApiFunctionCode.ZamknijTowar));

                result = AddAttribute(xlProduct.GIDNumer, xlProduct.GIDTyp, xlProduct.GIDFirma, xlProduct.GIDLp, "Towary_ZrodlowyGidNumer", product.Id.ToString());
                if (result != 0)
                    throw new Exception($"Error when adding attribute Towary_ZrodlowyGidNumer. Code: {result}");

                ManageTransaction(1);
            }
            catch
            {
                if (ManageTransaction(3) == 1)
                {
                    ManageTransaction(2);
                }
                throw;
            }
        }

        private int AddAttribute(int id, int type, int company, int lp, string className, string value)
        {
            AttachThreadToClarion(1);
            XLAtrybutInfo_20251 xlAttribute = new XLAtrybutInfo_20251
            {
                Wersja = _settings.ApiVersion,
                GIDTyp = type,
                GIDFirma = company,
                GIDNumer = id,
                GIDLp = lp,
                Klasa = className,
                Wartosc = value
            };

            return cdn_api.cdn_api.XLDodajAtrybut(_xlSessionId, xlAttribute);
        }

        private int ManageTransaction(int type)
        {
            XLTransakcjaInfo_20251 xLTransakcja = new XLTransakcjaInfo_20251
            {
                Wersja = _settings.ApiVersion,
                Tryb = type
            };

            int result = cdn_api.cdn_api.XLTransakcja(_xlSessionId, xLTransakcja);

            if (result != 1)
            {
                throw new Exception($"Transaction error. Code: {result}");
            }
            return xLTransakcja.TransakcjaAktywna;
        }

        private string CheckError(int errorCode, XlApiFunctionCode functionCode)
        {
            XLKomunikatInfo_20251 xLKomunikat = new XLKomunikatInfo_20251
            {
                Wersja = _settings.ApiVersion,
                Funkcja = (int)functionCode,
                Blad = errorCode,
                Tryb = 0
            };
            int result = cdn_api.cdn_api.XLOpisBledu(xLKomunikat);

            if (result == 0)
                return xLKomunikat.OpisBledu;
            else
                return $"Error attempting to check error. Code: {result}";
        }
    }
}

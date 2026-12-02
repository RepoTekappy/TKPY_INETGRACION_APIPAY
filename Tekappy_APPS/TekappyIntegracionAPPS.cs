using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Security.Policy;
using System.ServiceProcess;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Timers;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;

namespace Tekappy_IntegracionIRSA
{
    public partial class TekappyIntegracionAPPS : ServiceBase
    {
        #region " VARIABLES Y CONSTANTES PRIVADAS"

        private string IpHq;

        //const string strCnnOra_rpt = "Provider=OraOLEDB.Oracle;Data Source=RPROODS;User Id=reportuser;Password=report;";
        const string strCnnOra_rpt = "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";
        private string strCnnOra_rpt_hq;
        const string IniFile = "TEKAPPY_ConfigService.ini";

        //Integracion Apipay
        private Timer tEnviaVentaApiPay;
        private string strIntervaloEjecucionApiPay;
        private string strCantidadRegistrosApiPay;
        private string strURLServicioApiPay;
        private string strURLServicioApiPay2;
        private string strURLServicioApiPay3;
        private bool activoEnvioApiPay;

        private Timer tSincronizaApiPayHQ;
        private string strIntervaloSincronizaApiPayHQ;
        private bool activoSincronizaApiPayHQ;

        //Integracion Ejemplo
        private Timer tProcesaDocumento;
        private string strIntervaloEjecucion;  //intervalo de ejecucion del servicio
        private string strCantidadRegistros;  //intervalo de ejecucion del servicio
        private string strURLServicio;  //intervalo de ejecucion del serviciour
        private bool activoIRSA;


        //Integracion Vendedor IO
        private Timer tEnviaVendedorIO;
        private string strIntervaloEnviaVendedorIO;  //intervalo de ejecucion del servicio
        private string strURLServicioEnviaVendedorIO;  //intervalo de ejecucion del servicio
        private string strCantidadRegistrosEnviaVendedorIO;  //intervalo de ejecucion del servicio
        private string strURLServicioTokenEnviaVendedorIO;
        private bool activoEnviaVendedorIO;

        // Integracion Actualiza Correlativo 
        private Timer tActualizaCorrelativo;
        private string strIntervaloActualizaCorrelativo;
        private string strURLServicioActualizaCorrelativo;
        private string strCantidadRegistrosActualizaCorrelativo;
        private string strURLServicioTokenActualizaCorrelativo;
        private bool activoEnviaActualizaCorrelativo;
        private string strURLServicioTokeAuthRS;

        // Integracion SincronizaTiendasCorrelativo
        private Timer tSincronizaTiendasCorrelativo;
        private string strIntervaloSincronizaTiendasCorrelativo;
        private string strURLServicioSincronizaTiendasCorrelativo;
        private string strURLServicioTokenSincronizaTiendasCorrelativo;
        private bool activoSincronizaTiendasCorrelativo;

        // Integracion SincronizaTiendasCorrelativoPRISM
        private Timer tSincronizaTiendasCorrelativoPRISM;
        private string strIntervaloSincronizaTiendasCorrelativoPRISM;
        private bool activoSincronizaTiendasCorrelativoPRISM;
        private string strIpPrismDB;
        private string strStoreNoTienda; //storeNoTienda

        // Integracion ENVIO CONTACTO CORDIAL
        private Timer tEnviaContactoCordial;
        private string strIntervaloEnviaContactoCordial;       // intervalo de ejecución del servicio
        private string strCantidadRegistrosEnviaContactoCordial; // cantidad de registros a procesar
        private string strURLServicioEnviaContactoCordial;     // endpoint API cordial
        private string strUserServicioEnviaContactoCordial; // endpoint user API
        private string strPasswordServicioEnviaContactoCordial; // endpoint password API
        private bool activoEnviaContactoCordial;               // activar o desactivar servicio


        // Integracion ENVIO Venta CORDIAL
        private Timer tEnviaVentaCordial;
        private string strIntervaloEnviaVentaCordial;       // intervalo de ejecución del servicio
        private string strCantidadRegistrosEnviaVentaCordial; // cantidad de registros a procesar
        private string strURLServicioEnviaVentaCordial;     // endpoint API cordial
        private string strUserServicioEnviaVentaCordial; // endpoint user API
        private string strPasswordServicioEnviaVentaCordial; // endpoint password API
        private bool activoEnviaVentaCordial;               // activar o desactivar servicio

        //servicio ENTREGA JSON EP-03
        private Timer tEnviaJsonVentaOms;
        private string strIntervaloEnviaJsonVentaOms;
        private bool activoEnviaJsonVentaOms;
        private string strUrlServicioVentaPOS;
        private string strTokenServicioVentaPOS;
        private string strUrlSoapDTE;
        private string strRutEmpresaDTE;
        private string strTipoDocDTE;
        private string strUserDTE;
        private string strPwdDTE;
        private string strLimiteIntentosEnvio;

        // CUPON FUNCIONARIOS
        private Timer tCuponFuncionarios;
        private string strIntervaloCuponFuncionarios;
        private string strCantidadRegistrosCuponFuncionarios;
        private bool activoCuponFuncionarios;

        // Integracion ActualizaCorrelativoPRISM
        private Timer tActualizaCorrelativoPRISM;
        private string strIntervaloActualizaCorrelativoPRISM;
        private bool activoActualizaCorrelativoPRISM;
        private string strIpPrismDataBase;
        private string strStoreNoTiendaPrism;

        // SINCRONIZA_CORRELATIVO_PRISM_CO
        private Timer tSincronizaTiendasCorrelativoPrismColombia;          // Timer para ejecutar la sincronización periódicamente
        private string strIntervaloSincronizaTiendasCorrelativoPrismColombia; // Intervalo en milisegundos para el timer
        private bool activoSincronizaTiendasCorrelativoPrismColombia;       // Flag para activar/desactivar el timer
        private string strSbsNoColombia;                 // subsidiaria Colombia
        private string strCantidadTiendasColombia;       // cantidad de tiendas a procesar por ciclo
        private string strIpPrismDBColombia;             // IP PRISM central

        // ACTUALIZA_CORRELATIVO_PRISM_CO
        private Timer tActualizaCorrelativoPrismColombia;          // Timer para ejecutar actualización periódica
        private string strIntervaloActualizaCorrelativoPrismColombia; // Intervalo en milisegundos para el timer
        private bool activoActualizaCorrelativoPrismColombia;       // Flag para activar/desactivar el timer
        private string strIpPrismDBActualizaColombia;               // IP o hostname de la base PRISM en Colombia
        private string strCantidadTiendasActualizaColombia;         // cantidad de tiendas a procesar por ciclo
        private string strSbsNoActualizaColombia;                  // Número SBS que identifica al país (Colombia)

        // Integracion ENVIA TRAMA SOAP UY
        private Timer tEnviaTramaShopiUY;
        private string strIntervaloEnviaTramaShopiUY;
        private bool activoEnviaTramaShopiUY;
        private string strURLServicioEnviaTramaShopiUY;
        private string strCantidadRegistrosEnviaTramaShopiUY;
        private string ShoppingUYUser;
        private string ShoppingUYPass;

        /*Reposiciones*/

        //Integracion Stock actual
        private Timer tEnviaStockReposicion;
        private string strIntervaloEnviaStockReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioEnviaStockReposicion;  //intervalo de ejecucion del servicio
        private string strCantidadRegistrosStockReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioTokenStockReposicion;
        private bool activoEnviaStock;


        //Integracion Ventas HIS
        private Timer tEnviaVentaReposicion;
        private string strIntervaloEnviaVentaReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioEnviaVentaReposicion;  //intervalo de ejecucion del servicio
        private string strCantidadRegistrosVentaReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioTokenVentaReposicion;
        private bool activoEnviaVenta;


        //Integracion Stock actual
        private Timer tEnviaStockCDReposicion;
        private string strIntervaloEnviaStockCdReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioEnviaStockCDReposicion;  //intervalo de ejecucion del servicio
        private string strCantidadRegistrosStocCDkReposicion;  //intervalo de ejecucion del servicio
        private string strURLServicioTokenStockCDReposicion;
        private bool activoEnviaStockCD;
        // URL SAP
        private string strURLServicioSAPStock;
        private string strURLServicioSAPApiKey;



        /*  Control de version de servicio */
        private bool activoControlVersion;
        private Timer tControlVersion;
        private string NOMBRE_SERVICIO = "APIPAY";
        private string VERSION_SERVICIO = "5";
        private string strIntervaloEjecucionControlVersion;
        private readonly object lockControlServicioHQ = new object();
        // NOMBRE con que cada funcion se marca en TKPY_CONTROL_SERVICIOS al terminar
        private const string NOMBRE_SERVICIO_APIPAY_ENVIO = "APIPAY_ENVIO";   // activoAPIPAY   -> EnviaVentasApiPay
        private const string NOMBRE_SERVICIO_APIPAY_HQ = "APIPAY_HQ";         // activoAPIPAYHQ -> SincronizaApiPayHQ

        /*  Fin configuracion control version */


        /*Fin de reposiciones*/


        /*Levis*/

        private Timer tEnviaVentaLevis;
        private string strIntervaloEnviaVentaLevis;  //intervalo de ejecucion del servicio
        private string strURLServicioEnviaVentaLevis;  //intervalo de ejecucion del servicio
        private string strCantidadRegistrosVentaLevis;  //intervalo de ejecucion del servicio
        private string strURLServicioTokenVentaLevis;
        private bool activoEnviaLevis;


        private string strServidorSMTP;          //direccion servidor smtp
        private string strPuerto;                //puerto para envio de correos
        private bool boolSSL;                    //flag para transmision ssl
        private string strUsuario;               //usuario de la cuenta de correo
        private string strPassword;              //password de la cuenta de correo
        private string strFrom;                  //cuenta de correo por la cual se enviaran las notificaciones
        #endregion




        public TekappyIntegracionAPPS()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            WriteToFile("log", "servicio", "*****************************************************************");
            WriteToFile("log", "servicio", "Inicio Servicio Monitoreo");
            /*LEER PARAMETROS PARA ENVIO DE EMAILS */
            LeerParametros();

            //APIPAY
            tEnviaVentaApiPay = new Timer();
            tControlVersion = new Timer();

            /*
            tProcesaDocumento = new Timer();
            tEnviaVendedorIO = new Timer();
            tEnviaStockReposicion = new Timer();
            tEnviaVentaReposicion = new Timer();
            tEnviaVentaLevis = new Timer();
            tEnviaStockCDReposicion = new Timer();
            tActualizaCorrelativo = new Timer();
            tSincronizaTiendasCorrelativo = new Timer();
            tSincronizaTiendasCorrelativoPRISM = new Timer();
            tActualizaCorrelativoPRISM = new Timer();
            tEnviaJsonVentaOms = new Timer();  //servicio ENTREGA JSON EP-03
            tEnviaContactoCordial = new Timer(); // servicio ENVIA CONTACTO CORDIAL
            tCuponFuncionarios = new Timer();// CUPON FUNCIONARIOS
            tEnviaVentaCordial = new Timer(); // servicio ENVIA CONTACTO CORDIAL
            tSincronizaTiendasCorrelativoPrismColombia = new Timer(); // SINCRONIZA_CORRELATIVO_PRISM_CO
            tActualizaCorrelativoPrismColombia = new Timer(); // ACTUALIZA_CORRELATIVO_PRISM_CO
            tEnviaTramaShopiUY = new Timer(); // Integracion ENVIA TRAMA SOAP UY
            */
            if (string.IsNullOrEmpty(IniFile))
            {
                WriteToFile("log", "servicio", "ERROR no se pudo leer el archivo " + IniFile);
            }
            else
            {
                /* Referencia
                tProcesaDocumento.Elapsed += new ElapsedEventHandler(EnviaVentasIRSA);
                tProcesaDocumento.Interval = Int32.Parse(strIntervaloEjecucion) * 1000;
                if (activoIRSA) tProcesaDocumento.Start();
                */

                //APIPAY
                tEnviaVentaApiPay.Elapsed += new ElapsedEventHandler(EnviaVentasApiPay);
                tEnviaVentaApiPay.Interval = Int32.Parse(strIntervaloEjecucionApiPay) * 1000;
                if (activoEnvioApiPay) tEnviaVentaApiPay.Start();

                tSincronizaApiPayHQ = new Timer();

                tSincronizaApiPayHQ.Elapsed += new ElapsedEventHandler(SincronizaApiPayHQ);
                tSincronizaApiPayHQ.Interval = Int32.Parse(strIntervaloSincronizaApiPayHQ) * 1000;

                if (activoSincronizaApiPayHQ)
                    tSincronizaApiPayHQ.Start();


                tControlVersion.Elapsed += new ElapsedEventHandler(ControlVersion);
                tControlVersion.Interval = Int32.Parse(strIntervaloEjecucionControlVersion) * 1000;
                if (activoControlVersion) tControlVersion.Start();
                //FIN APIPAY

                /*
                tEnviaVendedorIO.Elapsed += new ElapsedEventHandler(EnviaVendedorIO);
                tEnviaVendedorIO.Interval = Int32.Parse(strIntervaloEnviaVendedorIO) * 1000;
                if (activoEnviaVendedorIO) tEnviaVendedorIO.Start();

                tEnviaStockReposicion.Elapsed += new ElapsedEventHandler(EnviaStockReposicion);
                tEnviaStockReposicion.Interval = Int32.Parse(strIntervaloEnviaStockReposicion) * 1000;
                if (activoEnviaStock) tEnviaStockReposicion.Start();

                tEnviaVentaReposicion.Elapsed += new ElapsedEventHandler(EnviaVentaReposicion);
                tEnviaVentaReposicion.Interval = Int32.Parse(strIntervaloEnviaVentaReposicion) * 1000;
                if (activoEnviaVenta) tEnviaVentaReposicion.Start();

                tEnviaVentaLevis.Elapsed += new ElapsedEventHandler(EnviaVentaLevis);
                tEnviaVentaLevis.Interval = Int32.Parse(strIntervaloEnviaVentaLevis) * 1000;
                if (activoEnviaLevis) tEnviaVentaLevis.Start();

                tEnviaStockCDReposicion.Elapsed += new ElapsedEventHandler(EnviaSAPStockReposicion);
                tEnviaStockCDReposicion.Interval = Int32.Parse(strIntervaloEnviaStockCdReposicion) * 1000;
                if (activoEnviaStockCD) tEnviaStockCDReposicion.Start();

                tActualizaCorrelativo.Elapsed += new ElapsedEventHandler(ActualizaCorrelativo);
                tActualizaCorrelativo.Interval = Int32.Parse(strIntervaloActualizaCorrelativo) * 1000;
                if (activoEnviaActualizaCorrelativo) tActualizaCorrelativo.Start();

                tSincronizaTiendasCorrelativo.Elapsed += new ElapsedEventHandler(SincronizarTiendasCorrelativo);
                tSincronizaTiendasCorrelativo.Interval = Int32.Parse(strIntervaloSincronizaTiendasCorrelativo) * 1000;
                if (activoSincronizaTiendasCorrelativo) tSincronizaTiendasCorrelativo.Start();

                tSincronizaTiendasCorrelativoPRISM.Elapsed += new ElapsedEventHandler(SincronizarTiendasCorrelativoPRISM);
                tSincronizaTiendasCorrelativoPRISM.Interval = Int32.Parse(strIntervaloSincronizaTiendasCorrelativoPRISM) * 1000;
                if (activoSincronizaTiendasCorrelativoPRISM) tSincronizaTiendasCorrelativoPRISM.Start();

                // SINCRONIZA_CORRELATIVO_PRISM_CO
                tSincronizaTiendasCorrelativoPrismColombia = new Timer();
                tSincronizaTiendasCorrelativoPrismColombia.Elapsed += new ElapsedEventHandler(SincronizaTiendasCorrelativoPrismColombia);
                tSincronizaTiendasCorrelativoPrismColombia.Interval = Int32.Parse(strIntervaloSincronizaTiendasCorrelativoPrismColombia) * 1000;
                if (activoSincronizaTiendasCorrelativoPrismColombia) tSincronizaTiendasCorrelativoPrismColombia.Start();

                // ACTUALIZA_CORRELATIVO_PRISM_CO
                tActualizaCorrelativoPrismColombia = new Timer();
                tActualizaCorrelativoPrismColombia.Elapsed += new ElapsedEventHandler(ActualizaCorrelativoPrismColombia);
                tActualizaCorrelativoPrismColombia.Interval = Int32.Parse(strIntervaloActualizaCorrelativoPrismColombia) * 1000;
                if (activoActualizaCorrelativoPrismColombia) tActualizaCorrelativoPrismColombia.Start();

                // servicio ENVIA CONTACTO CORDIAL
                tEnviaContactoCordial.Elapsed += new ElapsedEventHandler(EnviaClienteCordial2);
                tEnviaContactoCordial.Interval = Int32.Parse(strIntervaloEnviaContactoCordial) * 1000;
                if (activoEnviaContactoCordial) tEnviaContactoCordial.Start();

                // servicio ENVIA CLIENTE CORDIAL
                tEnviaVentaCordial.Elapsed += new ElapsedEventHandler(EnviaVentaCordial);
                tEnviaVentaCordial.Interval = Int32.Parse(strIntervaloEnviaVentaCordial) * 1000;
                if (activoEnviaVentaCordial) tEnviaVentaCordial.Start();

                //servicio ENTREGA JSON EP-03
                tEnviaJsonVentaOms.Elapsed += new ElapsedEventHandler(EnviaJsonVentaOms);
                tEnviaJsonVentaOms.Interval = Int32.Parse(strIntervaloEnviaJsonVentaOms) * 1000;
                if (activoEnviaJsonVentaOms) tEnviaJsonVentaOms.Start();

                // CUPON FUNCIONARIOS
                /*tCuponFuncionarios.Elapsed += new ElapsedEventHandler(ProcesaCuponFuncionarios);
                tCuponFuncionarios.Interval = Int32.Parse(strIntervaloCuponFuncionarios) * 1000;
                if (activoCuponFuncionarios) tCuponFuncionarios.Start();

                tActualizaCorrelativoPRISM.Elapsed += new ElapsedEventHandler(ActualizaCorrelativoPRISM);
                tActualizaCorrelativoPRISM.Interval = Int32.Parse(strIntervaloActualizaCorrelativoPRISM) * 1000;
                if (activoActualizaCorrelativoPRISM) tActualizaCorrelativoPRISM.Start();

                // Integracion ENVIA TRAMA SOAP UY
                tEnviaTramaShopiUY = new Timer();
                tEnviaTramaShopiUY.Elapsed += new ElapsedEventHandler(EnviaTramaShopiUY);
                tEnviaTramaShopiUY.Interval = Int32.Parse(strIntervaloEnviaTramaShopiUY) * 1000;
                if (activoEnviaTramaShopiUY) tEnviaTramaShopiUY.Start();
                */
            }

        }

        protected override void OnStop()
        {
            //stop apipay
            tEnviaVentaApiPay.Stop();
            tSincronizaApiPayHQ.Stop();
            tControlVersion.Stop();
            //fin stop apipay

            /*
            tProcesaDocumento.Stop();
            tEnviaVendedorIO.Stop();
            tEnviaStockReposicion.Stop();
            tEnviaVentaReposicion.Stop();
            tEnviaVentaLevis.Stop();
            tEnviaStockCDReposicion.Stop();
            tEnviaVentaCordial.Stop();
            tEnviaContactoCordial.Stop();
            tEnviaTramaShopiUY.Stop();
            */
        }

        //Referencia Servicio
        private void EnviaVentasIRSA(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tProcesaDocumento.Stop();

            try
            {
                WriteToFile("log", "IntegracionIRSA", "Inicio Proceso integracion IRSA");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                // 1) Ejecutar el procedimiento que prepara las ventas
                using (var cmdSp = new OracleCommand("REPORTUSER.TKPY_INT_VENTAS_IRSA", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;
                    cmdSp.ExecuteNonQuery();
                }

                strSql = "SELECT * FROM REPORTUSER.TKPY_VENTAS_IRSA_HIS " +
                 "WHERE ESTADO = 'PENDIENTE' AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistros);
                    WriteToFile("Log", "IntegracionIRSA", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "IntegracionIRSA", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string sid = oDrDoc["SID"].ToString();
                    string json = oDrDoc["JSON"].ToString();

                    WriteToFile("log", "IntegracionIRSA", "Llamando servicio " + strURLServicio);
                    WriteToFile("log", "IntegracionIRSA", "json enviado " + json);

                    var client = new RestClient(strURLServicio);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "IntegracionIRSA", "Respuesta servicio " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado = string.Empty;

                        WriteToFile("log", "IntegracionIRSA", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.Status;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {
                            WriteToFile("log", "IntegracionIRSA", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKPY_VENTAS_IRSA_HIS SET ESTADO =:estado,RESPUESTA=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE SID = :sid ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "IntegracionIRSA", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "IntegracionIRSA", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tProcesaDocumento.Start();
            }

        }

        private void SincronizaApiPayHQ(object sender, ElapsedEventArgs args)
        {
            OracleConnection connLocal = null;
            OracleConnection connHQ = null;
            strCnnOra_rpt_hq = "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=" + IpHq + ")(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";


            tSincronizaApiPayHQ.Stop();

            try
            {
                WriteToFile("log", "SincronizaApiPayHQ", "***************************************");
                WriteToFile("log", "SincronizaApiPayHQ", "Inicio sincronización HQ");

                connLocal = new OracleConnection(strCnnOra_rpt);
                connLocal.Open();

                string qry = @"
            SELECT SID,
                   TENDER_SID,
                   ESTADO
            FROM REPORTUSER.TKPY_VENTAS_APIPAY
            WHERE EN_HQ IS NULL
              AND ESTADO IN ('OK','ERROR')";

                DataTable dt = new DataTable();

                using (OracleDataAdapter da = new OracleDataAdapter(qry, connLocal))
                {
                    da.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    WriteToFile("log", "SincronizaApiPayHQ", "No existen registros pendientes");
                    return;
                }

                connHQ = new OracleConnection(strCnnOra_rpt_hq);
                connHQ.Open();

                foreach (DataRow row in dt.Rows)
                {
                    string sid = row["SID"].ToString();
                    string tenderSid = row["TENDER_SID"].ToString();
                    string estado = row["ESTADO"].ToString();

                    try
                    {
                        WriteToFile("log", "SincronizaApiPayHQ",
                            "Procesando SID: " + sid +
                            " TENDER_SID: " + tenderSid +
                            " ESTADO: " + estado);

                        // UPDATE EN HQ
                        string[] tenderSids = tenderSid
    .Split(',')
    .Where(x => !string.IsNullOrWhiteSpace(x))
    .ToArray();

                        int rowsHQ = 0;

                        foreach (string sidTender in tenderSids)
                        {
                            string updateHQ = @"
                            UPDATE rps.tender
                            SET manual_remark = :estado
                            WHERE sid = :tender_sid";

                            using (OracleCommand cmdHQ =
                                new OracleCommand(updateHQ, connHQ))
                            {
                                cmdHQ.BindByName = true;

                                cmdHQ.Parameters.Add(
                                    ":estado",
                                    OracleDbType.Varchar2
                                ).Value = estado;

                                cmdHQ.Parameters.Add(
                                    ":tender_sid",
                                    OracleDbType.Int64
                                ).Value = Convert.ToInt64(sidTender);

                                rowsHQ += cmdHQ.ExecuteNonQuery();
                            }
                        }

                        // La venta esta en HQ solo si se encontraron TODOS sus tenders
                        bool ventaEnHQ = tenderSids.Length > 0 && rowsHQ == tenderSids.Length;

                        if (!ventaEnHQ)
                        {
                            // Venta aun no esta (o esta incompleta) en HQ: se deshace y se reintenta en el siguiente ciclo
                            new OracleCommand("ROLLBACK", connHQ).ExecuteNonQuery();

                            WriteToFile("log", "SincronizaApiPayHQ",
                                "Venta SID=" + sid + " pendiente: " + rowsHQ + " de " + tenderSids.Length +
                                " tenders en HQ. No se actualiza AUTH_CODE ni EN_HQ. Se reintenta.");
                            continue;
                        }

                        // Venta en HQ: completa AUTH_CODE desde EFTDATA6 en HQ
                        CompletaAuthCodeDesdeEftData6(connHQ, tenderSids, "SincronizaApiPayHQ");

                        new OracleCommand("COMMIT", connHQ).ExecuteNonQuery();

                        WriteToFile(
                            "log",
                            "SincronizaApiPayHQ",
                            $"Update HQ OK → tender_sids:{tenderSid} filas:{rowsHQ}"
                        );

                        // VENTA EN HQ -> COMPLETAR AUTH_CODE EN TIENDA Y MARCAR EN_HQ = 1
                        {
                            CompletaAuthCodeDesdeEftData6(connLocal, tenderSids, "SincronizaApiPayHQ");

                            string updateLocal = @"
                                UPDATE REPORTUSER.TKPY_VENTAS_APIPAY
                                SET EN_HQ = 1,
                                    FECHA_MODIFICACION = SYSDATE
                                WHERE SID = :sid
                                AND DBMS_LOB.COMPARE(TENDER_SID, :tender_sid) = 0";

                            OracleCommand cmdLocal = new OracleCommand(updateLocal, connLocal);
                            cmdLocal.BindByName = true;

                            cmdLocal.Parameters.Add(":sid", OracleDbType.Varchar2).Value = sid;
                            cmdLocal.Parameters.Add(":tender_sid", OracleDbType.Clob).Value = tenderSid;

                            int rowsLocal = cmdLocal.ExecuteNonQuery();

                            new OracleCommand("COMMIT", connLocal).ExecuteNonQuery();

                            WriteToFile("log", "SincronizaApiPayHQ",
                                "Registro marcado EN_HQ = 1. Filas: " + rowsLocal);
                        }
                    }
                    catch (Exception exFila)
                    {
                        WriteToFile("log", "SincronizaApiPayHQ",
                            "Error procesando registro: " + exFila.ToString());
                    }
                }

                WriteToFile("log", "SincronizaApiPayHQ", "Fin sincronización HQ");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "SincronizaApiPayHQ",
                    "Excepción general: " + ex.ToString());
            }
            finally
            {
                if (connHQ != null)
                {
                    connHQ.Close();
                    connHQ.Dispose();
                }

                if (connLocal != null)
                {
                    connLocal.Close();
                    connLocal.Dispose();
                }

                // Marca en HQ que la funcion SincronizaApiPayHQ termino (aunque no haya sincronizado nada)
                MarcaControlServicioHQ(NOMBRE_SERVICIO_APIPAY_HQ, "SincronizaApiPayHQ");

                tSincronizaApiPayHQ.Start();
            }
        }

        private void EnviaVentasApiPay(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaVentaApiPay.Stop();

            try
            {
                WriteToFile("log", "EnvioVentasApiPay", "****************************************************************");
                WriteToFile("log", "EnvioVentasApiPay", "Inicio Envio ventas a APIPAY");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                using (var cmdSp = new OracleCommand("REPORTUSER.TKPY_ENVIO_VENTAS_APIPAY", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;

                    var pRespuesta = new OracleParameter("P_RESPUESTA", OracleDbType.Clob, ParameterDirection.Output);
                    cmdSp.Parameters.Add(pRespuesta);
                    cmdSp.ExecuteNonQuery();

                    string respuestaSP = "";
                    if (pRespuesta.Value != null && pRespuesta.Value is OracleClob clob && !clob.IsNull)
                        respuestaSP = clob.Value;

                    WriteToFile("log", "EnvioVentasApiPay", "Respuesta Procedimiento de almacenado (estado , doc_sid, tender_sid) : " + respuestaSP);

                    if (respuestaSP.Contains("ERROR||"))
                    {
                        WriteToFile("log", "EnvioVentasApiPay", "El Procedimiento no encontro datos");

                    }
                }

                strSql = "SELECT * FROM REPORTUSER.TKPY_VENTAS_APIPAY " +
                 "WHERE ESTADO = 'PENDIENTE' AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosApiPay);
                    WriteToFile("log", "EnvioVentasApiPay", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnvioVentasApiPay", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string sid = oDrDoc["SID"].ToString();
                    string tender_sid = oDrDoc["TENDER_SID"].ToString();
                    string[] tenderSids = tender_sid
                    .Split(',')
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToArray();


                    string json = oDrDoc["JSON_ENVIO"].ToString();
                    string integrado = oDrDoc["INTEGRADO"].ToString();

                    string urlServicio;
                    string tipoEnvio;

                    switch (integrado)
                    {
                        case "1":
                            urlServicio = strURLServicioApiPay2;
                            tipoEnvio = "Integrado (CN)";
                            break;

                        case "2":
                            urlServicio = strURLServicioApiPay3;
                            tipoEnvio = "Confirmación offline (CVT /offlineConfirm)";
                            break;

                        default:
                            urlServicio = strURLServicioApiPay;
                            tipoEnvio = "Manual (VT)";
                            break;
                    }

                    WriteToFile("log", "EnvioVentasApiPay",
                        "Tipo de envío (0: Manual, 1: Integrado, 2: Confirmación offline): " + integrado + " - " + tipoEnvio);

                    WriteToFile("log", "EnvioVentasApiPay", "Llamando servicio " + urlServicio);
                    WriteToFile("log", "EnvioVentasApiPay", "json enviado " + json);

                    var client = new RestClient(urlServicio);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddParameter("application/json", json, ParameterType.RequestBody);

                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "EnvioVentasApiPay",
                        "StatusCode: " + response.StatusCode +
                        " IsSuccessful: " + response.IsSuccessful);

                    WriteToFile("log", "EnvioVentasApiPay",
                        "Content: " + response.Content);

                    if (!string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        WriteToFile("log", "EnvioVentasApiPay",
                            "ErrorMessage: " + response.ErrorMessage);

                        WriteToFile("log", "EnvioVentasApiPay",
                            "ErrorException: " + response.ErrorException);
                    }

                    conn2 = new OracleConnection(strCnnOra_rpt);
                    conn2.Open();

                    try
                    {
                        // ============================================================
                        // CASO 1: LA LLAMADA AL ENDPOINT FALLÓ
                        // ============================================================
                        if (!response.IsSuccessful)
                        {
                            WriteToFile(
                                "log",
                                "EnvioVentasApiPay",
                                "La llamada al endpoint falló. Se marcará la venta como ERROR."
                            );

                            string errorResponse = "";

                            if (!string.IsNullOrEmpty(response.ErrorMessage))
                            {
                                errorResponse = response.ErrorMessage;
                            }
                            else if (!string.IsNullOrEmpty(response.Content))
                            {
                                errorResponse = response.Content;
                            }
                            else
                            {
                                errorResponse = "Error en llamada al endpoint. StatusCode: "
                                                + response.StatusCode;
                            }

                            string qryUpdateError = @"
                                UPDATE REPORTUSER.TKPY_VENTAS_APIPAY
                                SET ESTADO = :estado,
                                    CODIGO_RESPUESTA = :cod_respuesta,
                                    RESPUESTA = :respuesta,
                                    FECHA_MODIFICACION = SYSDATE
                                WHERE SID = :sid
                                AND DBMS_LOB.COMPARE(TENDER_SID, :tender_sid) = 0";

                            using (OracleCommand cmdError = new OracleCommand(qryUpdateError, conn2))
                            {
                                cmdError.BindByName = true;

                                cmdError.Parameters.Add(":estado", OracleDbType.Varchar2)
                                    .Value = "ERROR";

                                cmdError.Parameters.Add(":cod_respuesta", OracleDbType.Int32)
                                    .Value = (int)response.StatusCode;

                                cmdError.Parameters.Add(":respuesta", OracleDbType.Varchar2)
                                    .Value = errorResponse;

                                cmdError.Parameters.Add(":sid", OracleDbType.Varchar2)
                                    .Value = sid;

                                cmdError.Parameters.Add(":tender_sid", OracleDbType.Clob)
                                    .Value = tender_sid;

                                int rowsError = cmdError.ExecuteNonQuery();

                                WriteToFile(
                                    "log",
                                    "EnvioVentasApiPay",
                                    "UPDATE ERROR TKPY_VENTAS_APIPAY. Filas actualizadas: "
                                    + rowsError
                                );
                            }

                            // Marcar también los tender como ERROR
                            int rowsTccError = 0;

                            foreach (string sidTender in tenderSids)
                            {
                                string updateTccError = @"
                                    UPDATE rps.tender
                                    SET manual_remark = :estado
                                    WHERE sid = :tender_sid";

                                using (OracleCommand cmdTccError =
                                       new OracleCommand(updateTccError, conn2))
                                {
                                    cmdTccError.BindByName = true;

                                    cmdTccError.Parameters.Add(":estado", OracleDbType.Varchar2)
                                        .Value = "ERROR";

                                    cmdTccError.Parameters.Add(":tender_sid", OracleDbType.Int64)
                                        .Value = Convert.ToInt64(sidTender);

                                    rowsTccError += cmdTccError.ExecuteNonQuery();
                                }
                            }

                            WriteToFile(
                                "log",
                                "EnvioVentasApiPay",
                                "TENDER marcado como ERROR. Filas actualizadas: "
                                + rowsTccError
                            );

                            new OracleCommand("COMMIT", conn2).ExecuteNonQuery();

                            WriteToFile(
                                "log",
                                "EnvioVentasApiPay",
                                "Transacción de ERROR completada OK"
                            );

                            WriteToFile(
                                "log",
                                "EnvioVentasApiPay",
                                "***********************************************"
                            );

                            return;
                        }


                        // ============================================================
                        // CASO 2: LA LLAMADA FUE EXITOSA
                        // ============================================================

                        if (!string.IsNullOrEmpty(response.Content))
                        {
                            respuesta = response.Content;

                            var opts = new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            };

                            var payload =
                                JsonSerializer.Deserialize<EndpointResponseApiPay>(
                                    respuesta,
                                    opts
                                );

                            string qryUpdate = @"
                                UPDATE REPORTUSER.TKPY_VENTAS_APIPAY
                                SET ESTADO = :estado,
                                    CODIGO_RESPUESTA = :cod_respuesta,
                                    RESPUESTA = :respuesta,
                                    FECHA_MODIFICACION = SYSDATE
                                WHERE SID = :sid
                                AND DBMS_LOB.COMPARE(TENDER_SID, :tender_sid) = 0";

                            using (OracleCommand cmdUpdate =
                                   new OracleCommand(qryUpdate, conn2))
                            {
                                cmdUpdate.BindByName = true;

                                var estadoResp = "";

                                if (payload.message == "Aprobado")
                                {
                                    estadoResp = "OK";
                                }
                                else
                                {
                                    estadoResp = "ERROR";
                                }

                                cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2)
                                    .Value = estadoResp;

                                cmdUpdate.Parameters.Add(":cod_respuesta", OracleDbType.Int32)
                                    .Value = payload.code;

                                cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2)
                                    .Value = response.Content;

                                cmdUpdate.Parameters.Add(":sid", OracleDbType.Varchar2)
                                    .Value = sid;

                                cmdUpdate.Parameters.Add(":tender_sid", OracleDbType.Clob)
                                    .Value = tender_sid;

                                int rows = cmdUpdate.ExecuteNonQuery();

                                WriteToFile(
                                    "log",
                                    "EnvioVentasApiPay",
                                    "Update para tabla REPORTUSER.TKPY_VENTAS_APIPAY : " +
                                    "[estado : " + estadoResp +
                                    ", cod_respuesta : " + payload.code +
                                    ", respuesta : " + response.Content +
                                    ", sid : " + sid +
                                    ", tender_sid :" + tender_sid
                                );

                                WriteToFile(
                                    "log",
                                    "EnvioVentasApiPay",
                                    "Filas actualizadas: " + rows
                                );

                                if (rows > 0)
                                {
                                    int rowsTcc = 0;

                                    foreach (string sidTender in tenderSids)
                                    {
                                        string updateTcc = @"
                                        UPDATE rps.tender
                                        SET manual_remark = :estado
                                        WHERE sid = :tender_sid";

                                        using (OracleCommand cmdTcc =
                                               new OracleCommand(updateTcc, conn2))
                                        {
                                            cmdTcc.BindByName = true;

                                            cmdTcc.Parameters.Add(":estado", OracleDbType.Varchar2)
                                                .Value = estadoResp;

                                            cmdTcc.Parameters.Add(":tender_sid", OracleDbType.Int64)
                                                .Value = Convert.ToInt64(sidTender);

                                            rowsTcc += cmdTcc.ExecuteNonQuery();
                                        }
                                    }

                                    WriteToFile(
                                        "log",
                                        "EnvioVentasApiPay",
                                        $"Update TENDER OK → estado:{estadoResp} | sids:{tender_sid} | filas:{rowsTcc}"
                                    );

                                    new OracleCommand("COMMIT", conn2).ExecuteNonQuery();

                                    WriteToFile(
                                        "log",
                                        "EnvioVentasApiPay",
                                        "Transacción completada OK"
                                    );
                                }
                                else
                                {
                                    WriteToFile(
                                        "log",
                                        "EnvioVentasApiPay",
                                        "No se actualizó TKPY_VENTAS_APIPAY, no se toca tender"
                                    );
                                }
                            }
                        }

                        WriteToFile(
                            "log",
                            "EnvioVentasApiPay",
                            "***********************************************"
                        );
                    }
                    catch (Exception ex2)
                    {
                        WriteToFile(
                            "log",
                            "EnvioVentasApiPay",
                            "Excepción: \r\n" + ex2.ToString()
                        );
                    }
                    finally
                    {
                        conn2.Close();
                        conn2.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile("log", "EnvioVentasApiPay", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                // Null-safe: si la conexion no se pudo abrir, igual se marca y se reinicia el timer
                if (connPrincipal != null)
                {
                    connPrincipal.Close();
                    connPrincipal.Dispose();
                }

                // Marca en HQ que la funcion EnviaVentasApiPay termino (aunque no haya enviado nada)
                MarcaControlServicioHQ(NOMBRE_SERVICIO_APIPAY_ENVIO, "EnvioVentasApiPay");

                tEnviaVentaApiPay.Start();
            }
        }

        private void EnviaVendedorIO(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaVendedorIO.Stop();

            try
            {
                WriteToFile("log", "IntegracionVendedorIO", "Inicio Proceso integracion vendedor IO");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                // 1) Ejecutar el procedimiento que prepara las ventas
                using (var cmdSp = new OracleCommand("REPORTUSER.TKPY_INT_EMPL_IO", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;
                    cmdSp.ExecuteNonQuery();
                }

                strSql = "SELECT * FROM REPORTUSER.TKP_EMPL_IO " +
                 "WHERE ESTADO = 'PENDIENTE' AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosEnviaVendedorIO);
                    WriteToFile("Log", "IntegracionVendedorIO", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "IntegracionVendedorIO", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string sid = oDrDoc["SID"].ToString();
                    string json = oDrDoc["JSON"].ToString();

                    WriteToFile("log", "IntegracionVendedorIO", "Llamando servicio " + strURLServicioEnviaVendedorIO);
                    WriteToFile("log", "IntegracionVendedorIO", "json enviado " + json);

                    var client = new RestClient(strURLServicioEnviaVendedorIO);
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", strURLServicioTokenEnviaVendedorIO);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "IntegracionVendedorIO", "Respuesta servicio " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado = string.Empty;

                        WriteToFile("log", "IntegracionVendedorIO", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.Status;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {
                            WriteToFile("log", "IntegracionVendedorIO", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKP_EMPL_IO SET ESTADO =:estado,RESPUESTA=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE SID = :sid ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "IntegracionVendedorIO", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "IntegracionVendedorIO", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaVendedorIO.Start();
            }

        }



        /// <summary>
        /// Copia EFTDATA6 en AUTH_CODE cuando AUTH_CODE viene vacio o NULL, en
        /// RPS.TENDER_CREDIT_CARD y RPS.TENDER_DEBIT_CARD, solo para los tenders indicados.
        /// Usa la conexion recibida (tienda o HQ); el COMMIT lo hace quien llama.
        /// Nunca lanza excepcion: si falla solo deja registro en el log.
        /// </summary>
        private void CompletaAuthCodeDesdeEftData6(OracleConnection conn, string[] tenderSids, string logName)
        {
            string[] tablas = { "RPS.TENDER_CREDIT_CARD", "RPS.TENDER_DEBIT_CARD" };

            foreach (string sidTender in tenderSids)
            {
                long tenderSid;
                if (!long.TryParse(sidTender.Trim(), out tenderSid)) continue;

                foreach (string tabla in tablas)
                {
                    try
                    {
                        // TRIM(AUTH_CODE) IS NULL cubre NULL, '' y solo espacios
                        string qry = "UPDATE " + tabla + " SET AUTH_CODE = EFTDATA6 " +
                                     "WHERE TENDER_SID = :tender_sid " +
                                     "AND EFTDATA6 IS NOT NULL " +
                                     "AND TRIM(AUTH_CODE) IS NULL";

                        using (OracleCommand cmd = new OracleCommand(qry, conn))
                        {
                            cmd.BindByName = true;
                            cmd.Parameters.Add(":tender_sid", OracleDbType.Int64).Value = tenderSid;
                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                                WriteToFile("log", logName, "AUTH_CODE completado desde EFTDATA6 en " + tabla + " TENDER_SID=" + tenderSid + " filas=" + filas);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Ej: ORA-12899 si EFTDATA6 es mas largo que AUTH_CODE
                        WriteToFile("log", logName, "Error completando AUTH_CODE en " + tabla + " TENDER_SID=" + tenderSid + ": " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Al terminar una funcion APIPAY registra su marca en HQ (REPORTUSER.TKPY_CONTROL_SERVICIOS)
        /// usando las columnas existentes de la tabla y el mismo esquema que ControlVersion:
        /// si no existe el registro (NOMBRE + SBS_NO + STORE_NO) lo inserta, si existe lo actualiza.
        /// Nunca lanza excepcion: si falla solo deja registro en el log, para no afectar el proceso de ventas.
        /// </summary>
        private void MarcaControlServicioHQ(string nombreServicio, string logName)
        {
            string cnnHq = "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=" + IpHq + ")(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";

            try
            {
                string vStoreNo = null;
                decimal vSbsNo = 0;
                string vStoreNombre = string.Empty;

                using (OracleConnection connLocal = new OracleConnection(strCnnOra_rpt))
                {
                    connLocal.Open();

                    string strSqlStore = "SELECT S.STORE_NO, SU.SBS_NO, S.STORE_NAME FROM RPS.CONTROLLER C " +
                                         "JOIN RPS.STORE S ON S.SID = C.STORE_SID " +
                                         "JOIN RPS.SUBSIDIARY SU ON SU.SID = C.DEFAULT_SBS_SID " +
                                         "WHERE C.ACTIVE = 1";
                    using (OracleCommand cmdStore = new OracleCommand(strSqlStore, connLocal))
                    using (OracleDataReader reader = cmdStore.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (!reader.IsDBNull(0)) vStoreNo = reader.GetDecimal(0).ToString();
                            if (!reader.IsDBNull(1)) vSbsNo = reader.GetDecimal(1);
                            if (!reader.IsDBNull(2)) vStoreNombre = reader.GetString(2);
                        }
                    }
                }

                if (vStoreNo == null)
                {
                    WriteToFile("log", logName, "MarcaControlServicioHQ: no se encontro controller activo. No se marca " + nombreServicio);
                    return;
                }

                using (OracleConnection connHq = new OracleConnection(cnnHq))
                {
                    connHq.Open();

                    string strSqlTabla = "SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'REPORTUSER' AND TABLE_NAME = 'TKPY_CONTROL_SERVICIOS'";
                    using (OracleCommand cmdTabla = new OracleCommand(strSqlTabla, connHq))
                    {
                        if (Convert.ToInt32(cmdTabla.ExecuteScalar()) == 0)
                        {
                            WriteToFile("log", logName, "MarcaControlServicioHQ: la tabla REPORTUSER.TKPY_CONTROL_SERVICIOS no existe en " + IpHq + ". No se marca " + nombreServicio);
                            return;
                        }
                    }

                    string vRutaInstalacion = AppDomain.CurrentDomain.BaseDirectory;

                    // El lock evita que dos timers del servicio inserten el mismo registro a la vez
                    lock (lockControlServicioHQ)
                    {
                        string strSqlExiste = "SELECT COUNT(*) FROM REPORTUSER.TKPY_CONTROL_SERVICIOS WHERE NOMBRE = :nombre AND SBS_NO = :sbs AND STORE_NO = :store";
                        int existe;
                        using (OracleCommand cmdExiste = new OracleCommand(strSqlExiste, connHq))
                        {
                            cmdExiste.BindByName = true;
                            cmdExiste.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = nombreServicio;
                            cmdExiste.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                            cmdExiste.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo;
                            existe = Convert.ToInt32(cmdExiste.ExecuteScalar());
                        }

                        if (existe == 0)
                        {
                            WriteToFile("log", logName, "MarcaControlServicioHQ: " + nombreServicio + " con version " + VERSION_SERVICIO + " no existe en TKPY_CONTROL_SERVICIOS. Se crea.");

                            string strSqlIns = "INSERT INTO REPORTUSER.TKPY_CONTROL_SERVICIOS (STORE_NO, SBS_NO, NOMBRE, VERSION, FECHA_CREACION, FECHA_ACTUALIZACION, RUTA_SERVICIO, STORE_NAME) " +
                                               "VALUES (:store, :sbs, :nombre, :version, SYSDATE, SYSDATE, :rutaArchivo, :storeName)";
                            using (OracleCommand cmdIns = new OracleCommand(strSqlIns, connHq))
                            {
                                cmdIns.BindByName = true;
                                cmdIns.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo;
                                cmdIns.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                                cmdIns.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = nombreServicio;
                                cmdIns.Parameters.Add(":version", OracleDbType.Varchar2).Value = VERSION_SERVICIO;
                                cmdIns.Parameters.Add(":rutaArchivo", OracleDbType.Varchar2).Value = vRutaInstalacion;
                                cmdIns.Parameters.Add(":storeName", OracleDbType.Varchar2).Value = vStoreNombre;
                                cmdIns.ExecuteNonQuery();
                            }

                            WriteToFile("log", logName, "MarcaControlServicioHQ: " + nombreServicio + " creado. STORE_NO=" + vStoreNo + " SBS_NO=" + vSbsNo);
                        }
                        else
                        {
                            string strSqlUpd = "UPDATE REPORTUSER.TKPY_CONTROL_SERVICIOS SET VERSION = :version, FECHA_ACTUALIZACION = SYSDATE, RUTA_SERVICIO = :rutaArchivo, STORE_NAME = :storeName " +
                                               "WHERE NOMBRE = :nombre AND SBS_NO = :sbs AND STORE_NO = :store";
                            using (OracleCommand cmdUpd = new OracleCommand(strSqlUpd, connHq))
                            {
                                cmdUpd.BindByName = true;
                                cmdUpd.Parameters.Add(":version", OracleDbType.Varchar2).Value = VERSION_SERVICIO;
                                cmdUpd.Parameters.Add(":rutaArchivo", OracleDbType.Varchar2).Value = vRutaInstalacion;
                                cmdUpd.Parameters.Add(":storeName", OracleDbType.Varchar2).Value = vStoreNombre;
                                cmdUpd.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = nombreServicio;
                                cmdUpd.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                                cmdUpd.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo;
                                int filas = cmdUpd.ExecuteNonQuery();

                                WriteToFile("log", logName, "MarcaControlServicioHQ: " + nombreServicio + " actualizado. STORE_NO=" + vStoreNo + " SBS_NO=" + vSbsNo + " filas=" + filas);
                            }
                        }

                        new OracleCommand("COMMIT", connHq).ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile("log", logName, "MarcaControlServicioHQ: error al marcar " + nombreServicio + ": " + ex.Message);
            }
        }

        private void ControlVersion(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection connLocal = null;
            string strSql = String.Empty;

            tControlVersion.Stop();

            try
            {
                WriteToFile("log", "ControlVersion", " ***********  Inicio Proceso integracion control de version  ***********");
                strCnnOra_rpt_hq = "Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=" + IpHq + ") (PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";
                connPrincipal = new OracleConnection(strCnnOra_rpt_hq);
                connPrincipal.Open();

                connLocal = new OracleConnection(strCnnOra_rpt);
                connLocal.Open();

                // ---------------------------------------------------------------
                // Control de versión del servicio APIPAY en REPORTUSER.TKPY_CONTROL_SERVICIOS
                // ---------------------------------------------------------------
                try
                {

                    WriteToFile("log", "ControlVersion", "Verificando existencia de tabla REPORTUSER.TKPY_CONTROL_SERVICIOS en la ip " + IpHq);

                    string strSqlTabla = "SELECT COUNT(*) FROM ALL_TABLES WHERE OWNER = 'REPORTUSER' AND TABLE_NAME = 'TKPY_CONTROL_SERVICIOS'";

                    OracleCommand cmdTabla = new OracleCommand(strSqlTabla, connPrincipal);
                    int existeTabla = Convert.ToInt32(cmdTabla.ExecuteScalar());

                    if (existeTabla == 0)
                    {
                        WriteToFile("log", "ControlVersion", "La tabla REPORTUSER.TKPY_CONTROL_SERVICIOS no existe. No se registra el control de versión del servicio " + NOMBRE_SERVICIO + ".");
                    }
                    else
                    {
                        WriteToFile("log", "ControlVersion", "Obteniendo STORE_NO y SBS_NO del controller activo");

                        decimal vStoreNo = 0;
                        string vStoreNombre = string.Empty;

                        string strSqlStore = "SELECT S.STORE_NO, S.STORE_NAME FROM RPS.CONTROLLER C JOIN RPS.STORE S ON S.SID = C.STORE_SID WHERE C.ACTIVE = 1";
                        WriteToFile("log", "ControlVersion", "Qry consulta store: " + strSqlStore);

                        OracleCommand cmdStore = new OracleCommand(strSqlStore, connLocal);
                        using (OracleDataReader reader = cmdStore.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal("STORE_NO")))
                                {
                                    vStoreNo = reader.GetDecimal(reader.GetOrdinal("STORE_NO"));
                                }

                                if (!reader.IsDBNull(reader.GetOrdinal("STORE_NAME")))
                                {
                                    vStoreNombre = reader.GetString(reader.GetOrdinal("STORE_NAME"));
                                }
                            }
                        }

                        decimal vSbsNo = 0;
                        string strSqlSbs = "SELECT SU.SBS_NO FROM RPS.CONTROLLER C JOIN RPS.SUBSIDIARY SU ON SU.SID = C.DEFAULT_SBS_SID WHERE C.ACTIVE = 1";
                        WriteToFile("log", "ControlVersion", "Qry consulta sbs: " + strSqlSbs);
                        OracleCommand cmdSbs = new OracleCommand(strSqlSbs, connLocal);
                        object oSbs = cmdSbs.ExecuteScalar();
                        if (oSbs != null && oSbs != DBNull.Value)
                        {
                            vSbsNo = Convert.ToDecimal(oSbs);
                        }

                        WriteToFile("log", "ControlVersion", "STORE_NO=" + vStoreNo + " SBS_NO=" + vSbsNo + " STORE_NAME= " + vStoreNombre);
                        string vRutaInstalacion = AppDomain.CurrentDomain.BaseDirectory;
                        WriteToFile("log", "ControlVersion", "Ruta de instalación=" + vRutaInstalacion);

                        lock (lockControlServicioHQ)
                        {
                            string strSqlExisteServicio = "SELECT COUNT(*) FROM REPORTUSER.TKPY_CONTROL_SERVICIOS WHERE NOMBRE = :nombre AND SBS_NO = :sbs AND STORE_NO = :store";
                            OracleCommand cmdExisteServicio = new OracleCommand(strSqlExisteServicio, connPrincipal);
                            cmdExisteServicio.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = NOMBRE_SERVICIO;
                            cmdExisteServicio.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                            cmdExisteServicio.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo.ToString();
                            int existeServicio = Convert.ToInt32(cmdExisteServicio.ExecuteScalar());

                            if (existeServicio == 0)
                            {
                                WriteToFile("log", "ControlVersion", "Servicio " + NOMBRE_SERVICIO + " con version " + VERSION_SERVICIO + " no existe en TKPY_CONTROL_SERVICIOS. Se crea.");

                                string strSqlInsert = "INSERT INTO REPORTUSER.TKPY_CONTROL_SERVICIOS (STORE_NO, SBS_NO, NOMBRE, VERSION, FECHA_CREACION, FECHA_ACTUALIZACION, RUTA_SERVICIO,STORE_NAME) " +
                                                       "VALUES (:store, :sbs, :nombre, :version, SYSDATE, SYSDATE,:rutaArchivo,:storeName)";
                                OracleCommand cmdInsert = new OracleCommand(strSqlInsert, connPrincipal);
                                cmdInsert.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo.ToString();
                                cmdInsert.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                                cmdInsert.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = NOMBRE_SERVICIO;
                                cmdInsert.Parameters.Add(":version", OracleDbType.Varchar2).Value = VERSION_SERVICIO;
                                cmdInsert.Parameters.Add(":rutaArchivo", OracleDbType.Varchar2).Value = vRutaInstalacion;
                                cmdInsert.Parameters.Add(":storeName", OracleDbType.Varchar2).Value = vStoreNombre;
                                cmdInsert.ExecuteNonQuery();

                                WriteToFile("log", "ControlVersion", "Servicio " + NOMBRE_SERVICIO + " creado exitosamente.");
                            }
                            else
                            {
                                WriteToFile("log", "ControlVersion", "Servicio " + NOMBRE_SERVICIO + " con version " + VERSION_SERVICIO + " ya existe en TKPY_CONTROL_SERVICIOS. Se actualiza fecha de modificación y versión.");

                                string strSqlUpdate = "UPDATE REPORTUSER.TKPY_CONTROL_SERVICIOS SET VERSION = :version, FECHA_ACTUALIZACION = SYSDATE , RUTA_SERVICIO = :rutaArchivo , STORE_NAME = :storeName   WHERE NOMBRE = :nombre AND SBS_NO = :sbs AND STORE_NO = :store";
                                OracleCommand cmdUpdate = new OracleCommand(strSqlUpdate, connPrincipal);
                                cmdUpdate.Parameters.Add(":version", OracleDbType.Varchar2).Value = VERSION_SERVICIO;
                                cmdUpdate.Parameters.Add(":rutaArchivo", OracleDbType.Varchar2).Value = vRutaInstalacion;
                                cmdUpdate.Parameters.Add(":storeName", OracleDbType.Varchar2).Value = vStoreNombre.ToString();
                                cmdUpdate.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = NOMBRE_SERVICIO;
                                cmdUpdate.Parameters.Add(":sbs", OracleDbType.Decimal).Value = vSbsNo;
                                cmdUpdate.Parameters.Add(":store", OracleDbType.Varchar2).Value = vStoreNo.ToString();


                                cmdUpdate.ExecuteNonQuery();

                                WriteToFile("log", "ControlVersion", "Servicio " + NOMBRE_SERVICIO + " actualizado exitosamente.");
                            }
                        } // fin lock
                    }
                }
                catch (Exception exControl)
                {
                    WriteToFile("log", "ControlVersion", "Excepción control versión servicio APIPAY: \r\n" + exControl.ToString());
                }
                // ---------------------------------------------------------------
                // Fin control de versión del servicio APIPAY
                // ---------------------------------------------------------------



            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                WriteToFile("log", "ControlVersion", " ***********  Fin Proceso integracion control de version  ***********");
                // Null-safe: si HQ no responde, igual se reinicia el timer
                if (connPrincipal != null)
                {
                    connPrincipal.Close();
                    connPrincipal.Dispose();
                }
                if (connLocal != null)
                {
                    connLocal.Close();
                    connLocal.Dispose();
                }
                tControlVersion.Start();
            }

        }
        //Recepciones
        //Envia desde PRISM vendedores con registro de entrada y salida
        private void EnviaStockReposicion(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaStockReposicion.Stop();

            try
            {
                WriteToFile("log", "EnviaStockReposicion", "Inicio Proceso integracion stock reposicion");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                // 1) Ejecutar el procedimiento que prepara las ventas
                using (var cmdSp = new OracleCommand("REPORTUSER.PROC_REPOSICION_STOCK", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;
                    cmdSp.ExecuteNonQuery();
                }

                strSql = "SELECT * FROM REPORTUSER.TKP_REPOSICIONES_STOCK " +
                 "WHERE ESTADO IN ('PENDIENTE','ERROR') AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosStockReposicion);
                    WriteToFile("Log", "EnviaStockReposicion", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaStockReposicion", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string alu = oDrDoc["ALU"].ToString();
                    string store_no = oDrDoc["STORE_NO"].ToString();
                    string sbs_no = oDrDoc["SBS_NO"].ToString();
                    string json = oDrDoc["JSON_ENVIO"].ToString();

                    WriteToFile("log", "EnviaStockReposicion", "Llamando servicio " + strURLServicioEnviaStockReposicion);
                    WriteToFile("log", "EnviaStockReposicion", "json enviado " + json);

                    var client = new RestClient(strURLServicioEnviaStockReposicion);
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", strURLServicioTokenStockReposicion);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "EnviaStockReposicion", "Respuesta servicio " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado = string.Empty;

                        WriteToFile("log", "EnviaStockReposicion", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.Status;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {
                            WriteToFile("log", "EnviaStockReposicion", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_STOCK SET ESTADO =:estado,json_respuesta=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE alu = :alu and sbs_no = :sbs_no and store_no = :store_no ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                            cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;
                            cmdUpdate.Parameters.Add(":store_no", OracleDbType.Varchar2).Value = store_no;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "EnviaStockReposicion", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "EnviaStockReposicion", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaStockReposicion.Start();
            }

        }


        private void EnviaVentaReposicion(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaVentaReposicion.Stop();

            try
            {
                WriteToFile("log", "EnviaVentaReposicion", "Inicio Proceso integracion venta his reposicion");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                // 1) Ejecutar el procedimiento que prepara las ventas
                using (var cmdSp = new OracleCommand("REPORTUSER.PROC_REPOSICION_VENTA_HIS", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;
                    cmdSp.ExecuteNonQuery();
                }

                strSql = "SELECT * FROM REPORTUSER.TKP_REPOSICIONES_VENTAS_HIS " +
                 "WHERE ESTADO IN ('PENDIENTE','ERROR') AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosVentaReposicion);
                    WriteToFile("Log", "EnviaVentaReposicion", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaVentaReposicion", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string alu = oDrDoc["ALU"].ToString();
                    string store_no = oDrDoc["STORE_NO"].ToString();
                    string sbs_no = oDrDoc["SBS_NO"].ToString();
                    string json = oDrDoc["JSON_ENVIO"].ToString();
                    string sid = oDrDoc["SID_VENTA"].ToString();

                    WriteToFile("log", "EnviaVentaReposicion", "Llamando servicio " + strURLServicioEnviaVentaReposicion);
                    WriteToFile("log", "EnviaVentaReposicion", "json enviado " + json);

                    var client = new RestClient(strURLServicioEnviaVentaReposicion);
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", strURLServicioTokenVentaReposicion);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "EnviaVentaReposicion", "Respuesta servicio " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado = string.Empty;

                        WriteToFile("log", "EnviaVentaReposicion", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.Status;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {
                            WriteToFile("log", "EnviaVentaReposicion", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_VENTAS_HIS SET ESTADO =:estado,json_respuesta=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE alu = :alu and sbs_no = :sbs_no and store_no = :store_no and sid_venta =:sid_venta ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                            cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;
                            cmdUpdate.Parameters.Add(":store_no", OracleDbType.Varchar2).Value = store_no;
                            cmdUpdate.Parameters.Add(":sid_venta", OracleDbType.Varchar2).Value = sid;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "EnviaVentaReposicion", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "EnviaVentaReposicion", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaVentaReposicion.Start();
            }

        }

        private void EnviaSAPStockReposicion(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaStockCDReposicion.Stop();

            try
            {
                WriteToFile("log", "EnviaStockCDReposicion", "Inicio Proceso integracion Stock CD reposicion");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();


                strSql = "SELECT * FROM REPORTUSER.TKP_REPOSICIONES_STOCK_CD " +
                 "WHERE ESTADO IN ('PENDIENTE','ERROR') AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosStocCDkReposicion);
                    WriteToFile("Log", "EnviaStockCDReposicion", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaStockCDReposicion", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string alu = oDrDoc["ALU"].ToString();
                    string sbs_no = oDrDoc["SBS_NO"].ToString();
                    string json = oDrDoc["JSON_ENVIO"].ToString();

                    WriteToFile("log", "EnviaStockCDReposicion", "Llamando servicio de SAP  " + strURLServicioSAPStock);
                    WriteToFile("log", "EnviaStockCDReposicion", "json enviado " + json);

                    var client = new RestClient(strURLServicioSAPStock);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Api-Key", strURLServicioSAPApiKey);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);


                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var respuestaSAP = response.Content;

                        var opts = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                        // DESERIALIZA COMO LISTA
                        var data = JsonSerializer.Deserialize<List<SAPStockResponse>>(respuestaSAP, opts);

                        if (data != null && data.Count > 0)
                        {
                            string cantidadSAP = data[0].cantidad;

                            WriteToFile("log", "EnviaStockCDReposicion", "Respuesta SAP " + respuestaSAP);


                            WriteToFile("log", "EnviaStockCDReposicion", "Enviando respuesta SAP a reposicion  " + strURLServicioEnviaStockCDReposicion + "/" + sbs_no);


                            var client2 = new RestClient(strURLServicioEnviaStockCDReposicion + "/" + sbs_no);
                            var request2 = new RestRequest(Method.PUT);
                            request2.AddHeader("Accept", "application/json");
                            request2.AddHeader("Content-Type", "application/json");
                            request2.AddHeader("Authorization", strURLServicioTokenStockCDReposicion);
                            request2.AddParameter("application/json", respuestaSAP, ParameterType.RequestBody);
                            IRestResponse response2 = client2.Execute(request2);

                            WriteToFile("log", "EnviaStockCDReposicion", "Respuesta servicio " + response2.Content);
                            if (!string.IsNullOrEmpty(response2.Content))
                            {
                                respuesta = response2.Content;
                                string estado = string.Empty;

                                WriteToFile("log", "EnviaStockCDReposicion", "Procesando respuesta ");
                                opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                                var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);

                                conn2 = new OracleConnection();
                                conn2.ConnectionString = strCnnOra_rpt;
                                conn2.Open();
                                try
                                {
                                    WriteToFile("log", "EnviaStockCDReposicion", "ejecutando Update ");
                                    string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_STOCK_CD SET ESTADO =:estado,json_respuesta=:respuesta , FECHA_MODIFICACION = SYSDATE, cantidad=:cantidad  WHERE alu = :alu and sbs_no = :sbs_no  ";
                                    OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                                    cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = "OK";
                                    cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                                    cmdUpdate.Parameters.Add(":cantidad", OracleDbType.Int64).Value = cantidadSAP;

                                    cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                                    cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;

                                    cmdUpdate.ExecuteNonQuery();
                                    WriteToFile("log", "EnviaStockCDReposicion", "Update ejecutado exitosamente ");
                                }
                                catch (Exception ex2)
                                {
                                    WriteToFile("log", "EnviaStockCDReposicion", "Excepción: \r\n" + ex2.ToString());

                                }
                                finally
                                {
                                    conn2.Close();
                                    conn2.Dispose();
                                }

                            }
                            else
                            {



                                WriteToFile("log", "EnviaStockCDReposicion", "No se encontro body en respuesta Reposicion ");
                                WriteToFile("log", "EnviaStockCDReposicion", "ejecutando Update ");
                                string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_STOCK_CD SET ESTADO = 'ERROR',json_respuesta='SIN BODY' , FECHA_MODIFICACION = SYSDATE WHERE alu = :alu and sbs_no = :sbs_no  ";
                                OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                                cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = "OK";
                                cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                                cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;


                            }
                        }
                        else
                        {

                            WriteToFile("log", "EnviaStockCDReposicion", "No se encontro body en SAP ");
                            WriteToFile("log", "EnviaStockCDReposicion", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_STOCK_CD SET ESTADO = 'ERROR',json_respuesta='SIN BODY' , FECHA_MODIFICACION = SYSDATE WHERE alu = :alu and sbs_no = :sbs_no  ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = "OK";
                            cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                            cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;


                        }
                    }
                    else
                    {


                        WriteToFile("log", "EnviaStockCDReposicion", "Error Api SAP " + response.StatusCode);
                        WriteToFile("log", "EnviaStockCDReposicion", "ejecutando Update ");
                        string qryUpdate = " UPDATE REPORTUSER.TKP_REPOSICIONES_STOCK_CD SET ESTADO = 'ERROR',json_respuesta=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE alu = :alu and sbs_no = :sbs_no  ";
                        OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                        cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = "OK";
                        cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = response.Content;
                        cmdUpdate.Parameters.Add(":alu", OracleDbType.Varchar2).Value = alu;
                        cmdUpdate.Parameters.Add(":sbs_no", OracleDbType.Varchar2).Value = sbs_no;

                    }



                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaStockCDReposicion.Start();
            }

        }



        private void EnviaVentaLevis(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;

            tEnviaVentaLevis.Stop();

            try
            {
                WriteToFile("log", "EnviaVentaLevis", "Inicio Proceso Ventas");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                // 1) Ejecutar el procedimiento que prepara las ventas
                /*
                using (var cmdSp = new OracleCommand("REPORTUSER.PROC_TKPY_GENERA_JSON_TCI_CONT", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;
                    cmdSp.ExecuteNonQuery();
                }*/

                strSql = "SELECT * FROM REPORTUSER.REPROCESO_CONTINGENCIA " +
                 "WHERE ESTADO_ENVIO = 'PENDIENTE' AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosVentaLevis);
                    WriteToFile("Log", "EnviaVentaLevis", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaVentaLevis", "No existen nuevas ventas para informar");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string json = oDrDoc["JSON"].ToString();
                    string sid = oDrDoc["SID"].ToString();

                    WriteToFile("log", "EnviaVentaLevis", "Llamando servicio " + strURLServicioEnviaVentaLevis);
                    WriteToFile("log", "EnviaVentaLevis", "json enviado " + json);


                    /*Revisar endpoint*/
                    var client = new RestClient(strURLServicioEnviaVentaLevis);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", strURLServicioTokenVentaLevis);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "EnviaVentaLevis", "Respuesta servicio " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado = string.Empty;


                        WriteToFile("log", "EnviaVentaLevis", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.Status;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {
                            WriteToFile("log", "EnviaVentaLevis", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.REPROCESO_CONTINGENCIA SET ESTADO_ENVIO =:estado,json_respuesta=:respuesta    WHERE  sid =:sid ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "EnviaVentaLevis", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "EnviaVentaLevis", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaVentaLevis.Start();
            }

        }

        private void ActualizaCorrelativo(object sender, ElapsedEventArgs args)
        {
            OracleConnection conn = null;

            tActualizaCorrelativo.Stop();
            try
            {
                WriteToFile("log", "ActualizaCorrelativo", "****************** Inicio proceso actualización correlativo ******************");
                WriteToFile("log", "ActualizaCorrelativo", "Intentando conectar a Oracle...");
                string tokenRS = ObtenerTokenAuthRS();
                WriteToFile("log", "ActualizaCorrelativo", "Token obtenido: " + tokenRS);
                conn = new OracleConnection(strCnnOra_rpt);
                conn.Open();
                WriteToFile("log", "ActualizaCorrelativo", "pasamos la conexion Oracle...");
                // : SELECT DESDE ARPIS_TD_MONITOR_FOLIOS_CONT (RS)
                WriteToFile("log", "ActualizaCorrelativo", "entrando a leer QUERY  :SELECT ID, PRISM_SBS_NO, PRISM_STORE_NO, TIPO_DOC, SERIE, FOLIO_ACTUAL FROM REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT WHERE ESTADO = 'PENDIENTE' AND ORIGEN = 'RS' AND ROWNUM <= :max ");
                string sql =

                    "    SELECT ID, PRISM_SBS_NO, PRISM_STORE_NO, TIPO_DOC, SERIE, FOLIO_ACTUAL " +
                    "    FROM REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                    "    WHERE ESTADO = 'PENDIENTE' AND ORIGEN = 'RS' AND ROWNUM <= :max ";

                WriteToFile("log", "ActualizaCorrelativo", "saliendo de leer la QUERY ");
                DataTable dt = new DataTable();
                using (var da = new OracleDataAdapter(sql, conn))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = 1;
                    da.Fill(dt); // llena el DataTable con máximo :max filasss
                    if (dt.Rows.Count == 0)
                    {
                        WriteToFile("log", "ActualizaCorrelativo", "No existen registros en estado PENDIENTE para procesar");
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    WriteToFile("log", "ActualizaCorrelativo", $"Procesando ID={row["ID"]} | STORE={row["PRISM_STORE_NO"]} | SERIE={row["SERIE"]} | FOLIO={row["FOLIO_ACTUAL"]}");
                    // : JSON que se envia al endpoint 
                    var bodyObj = new
                    {
                        //sbs_no = row["PRISM_SBS_NO"],
                        //tipo_doc = row["TIPO_DOC"],
                        id_tienda_prism = row["PRISM_STORE_NO"],
                        serie = row["SERIE"],
                        folio = row["FOLIO_ACTUAL"]
                    };

                    string json = JsonSerializer.Serialize(bodyObj);

                    WriteToFile("log", "ActualizaCorrelativo", "JSON enviado: " + json);

                    var client = new RestClient(strURLServicioActualizaCorrelativo);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("token", tokenRS);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);

                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "ActualizaCorrelativo", "Respuesta: " + response.Content);

                    var payload = JsonSerializer.Deserialize<EndpointResponse>(response.Content);
                    if (payload == null)
                    {
                        WriteToFile("log", "ActualizaCorrelativo", $"Respuesta inválida del endpoint | ID={row["ID"]} | STORE={row["PRISM_STORE_NO"]}");
                    }
                    else
                    {
                        WriteToFile("log", "ActualizaCorrelativo", $"Endpoint respondió STATUS={payload.Status} | ID={row["ID"]} | STORE={row["PRISM_STORE_NO"]}");
                    }

                    // : UPDATE SOBRE ARPIS_TD_MONITOR_FOLIOS_CONT
                    string estadoFinal;

                    if (payload != null &&
                        payload.Status != null &&
                        payload.Status.Equals("ok", StringComparison.OrdinalIgnoreCase))
                    {
                        estadoFinal = "FINALIZADO";
                    }
                    else
                    {
                        estadoFinal = "ERROR";
                    }
                    WriteToFile("log", "ActualizaCorrelativo", "entrando a leer la QUERY : UPDATE REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT SET ESTADO = :estado, FECHA_MODIFICACION = SYSDATE WHERE ID = :id");
                    string upd =
                            "UPDATE REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                            "SET ESTADO = :estado, FECHA_MODIFICACION = SYSDATE " +
                            "WHERE ID = :id";
                    WriteToFile("log", "ActualizaCorrelativo", $"Actualizando BD | ID={row["ID"]} | NUEVO_ESTADO={estadoFinal}");
                    using (OracleCommand cmd = new OracleCommand(upd, conn))
                    {
                        cmd.Parameters.Add(":estado", OracleDbType.Varchar2)
                           .Value = estadoFinal;

                        cmd.Parameters.Add(":id", OracleDbType.Decimal)
                           .Value = row["ID"];

                        int rows = cmd.ExecuteNonQuery();

                        WriteToFile("log", "ActualizaCorrelativo",
                            $"Update ejecutado. ID={row["ID"]} | Estado={estadoFinal} | Filas={rows}");
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile("log", "ActualizaCorrelativo", ex.ToString());
            }
            finally
            {
                conn?.Close();
                conn?.Dispose();
                tActualizaCorrelativo.Start();
            }
        }

        private void SincronizarTiendasCorrelativo(object sender, ElapsedEventArgs args)
        {
            OracleConnection conn = null;

            tSincronizaTiendasCorrelativo.Stop();

            try
            {
                WriteToFile("log", "SincronizarTiendasCorrelativo", "********** Inicio sincronización tiendas correlativo **********");

                // 1) Obtener token desde endpoint de autorización
                string tokenRS = ObtenerTokenAuthRS();
                WriteToFile("log", "SincronizarTiendasCorrelativo", "Token obtenido: " + tokenRS);

                // 2) Llamar endpoint correlativosPE con el token
                var client = new RestClient(strURLServicioSincronizaTiendasCorrelativo);
                var request = new RestRequest(Method.GET);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("token", tokenRS); // token obtenido dinámicamente
                IRestResponse response = client.Execute(request);

                if (string.IsNullOrEmpty(response.Content))
                {
                    WriteToFile("log", "SincronizarTiendasCorrelativo", "Respuesta vacía desde endpoint correlativosPE");
                    return;
                }

                // 3) Parsear JSON directamente como lista
                var tiendas = JsonSerializer.Deserialize<List<JsonElement>>(response.Content);

                if (tiendas == null || tiendas.Count == 0)
                {
                    WriteToFile("log", "SincronizarTiendasCorrelativo", "No se recibieron tiendas desde el endpoint");
                    return;
                }

                // 4) Conexión Oracle
                conn = new OracleConnection(strCnnOra_rpt);
                conn.Open();

                foreach (var tienda in tiendas)
                {
                    int prismStoreNo = tienda.GetProperty("id_tienda_prism").GetInt32();
                    string serie = tienda.GetProperty("serie").GetString();
                    string tipoDoc = "BOLETA"; // RS solo trabaja con BOLETAS
                    long folioActual = tienda.GetProperty("folio_actual").GetInt64();
                    string nombreTienda = tienda.GetProperty("nombre_tienda").GetString();

                    WriteToFile("log", "SincronizarTiendasCorrelativo", $"Procesando tienda PRISM_STORE_NO={prismStoreNo}");

                    // 5) Verificar si existe en la tabla REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT acá solo se valida existencia, no estado real
                    string sqlExiste =
                                     "SELECT COUNT(1) " +
                                     "FROM REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                                     "WHERE PRISM_STORE_NO = :prismStoreNo " +
                                     "AND ORIGEN = 'RS'";

                    using (OracleCommand cmdExiste = new OracleCommand(sqlExiste, conn))
                    {
                        cmdExiste.Parameters.Add(":prismStoreNo", OracleDbType.Int32)
                            .Value = prismStoreNo;

                        object estadoObj = cmdExiste.ExecuteScalar();

                        if (estadoObj != null && estadoObj != DBNull.Value)
                        {
                            string estadoActual = estadoObj.ToString();

                            // No actualizar si está en PENDIENTE
                            if (!estadoActual.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                            {
                                WriteToFile("log", "SincronizarTiendasCorrelativo",
                                    $"Tienda {prismStoreNo} en estado PENDIENTE, no se actualiza");

                                continue;
                            }

                            // Actualizar si NO está pendiente
                            WriteToFile("log", "SincronizarTiendasCorrelativo",
                                $"Tienda {prismStoreNo} existe y no está pendiente, se actualiza");

                            string sqlUpdate =
                                "UPDATE REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                                "SET SERIE = :serie, " +
                                "    FOLIO_ACTUAL = :folioActual, " +
                                "    ESTADO = 'FINALIZADO', " +
                                "    FECHA_MODIFICACION = SYSDATE " +
                                "WHERE PRISM_STORE_NO = :prismStoreNo " +
                                "  AND ORIGEN = 'RS'";

                            using (OracleCommand cmdUpd = new OracleCommand(sqlUpdate, conn))
                            {
                                cmdUpd.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                                cmdUpd.Parameters.Add(":folioActual", OracleDbType.Decimal).Value = folioActual;
                                cmdUpd.Parameters.Add(":prismStoreNo", OracleDbType.Int32).Value = prismStoreNo;

                                int filas = cmdUpd.ExecuteNonQuery();

                                WriteToFile(
                                    "log",
                                    "SincronizarTiendasCorrelativo",
                                    $"Tienda {prismStoreNo} ACTUALIZADA | SERIE={serie} | FOLIO={folioActual} | Filas={filas}"
                                );
                            }

                            continue;
                        }
                    }

                    // 6) Obtener IP desde RPS.STORE (solo Perú - SBS_NO = 5)
                    string direccionIp;

                    string sqlIp =
                        "SELECT NVL(s.SERVER_ADDRESS, '-') AS SERVER_ADDRESS " +
                        "FROM RPS.STORE s " +
                        "JOIN RPS.SUBSIDIARY sub ON s.SBS_SID = sub.SID " +
                        "WHERE s.STORE_NO = :storeNo " +
                        "AND sub.SBS_NO = 5";
                    WriteToFile("log", "SincronizarTiendasCorrelativo",
                        "SELECT NVL(s.SERVER_ADDRESS, '-') AS SERVER_ADDRESS FROM RPS.STORE s JOIN RPS.SUBSIDIARY sub ON s.SBS_SID = sub.SID WHERE s.STORE_NO = :storeNo AND sub.SBS_NO = 5");

                    using (OracleCommand cmdIp = new OracleCommand(sqlIp, conn))
                    {
                        cmdIp.Parameters.Add(":storeNo", OracleDbType.Int32)
                            .Value = prismStoreNo;

                        object ipResult = cmdIp.ExecuteScalar();
                        direccionIp = (ipResult == null || ipResult == DBNull.Value)
                            ? "-"
                            : ipResult.ToString();
                    }

                    // 7) INSERT en ARPIS_TD_MONITOR_FOLIOS_CONT sin usar la secuencia manual
                    string sqlInsert =
                        "INSERT INTO REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                        "(TIENDA_NOMBRE, DIRECCION_IP, PRISM_SBS_NO, PRISM_STORE_NO, " +
                        "TIPO_DOC, SERIE, FOLIO_ACTUAL, ESTADO, ORIGEN, FECHA_MODIFICACION) " +
                        "VALUES " +
                        "(:nombreTienda, :direccionIp, :sbsNo, :prismStoreNo, " +
                        ":tipoDoc, :serie, :folioActual, 'FINALIZADO', 'RS', SYSDATE)";
                    WriteToFile("log", "SincronizarTiendasCorrelativo",
                        "INSERT INTO REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT (TIENDA_NOMBRE, DIRECCION_IP, PRISM_SBS_NO, PRISM_STORE_NO, TIPO_DOC, SERIE, FOLIO_ACTUAL, ESTADO, ORIGEN, FECHA_MODIFICACION) VALUES (:nombreTienda, :direccionIp, :sbsNo, :prismStoreNo, :tipoDoc, :serie, :folioActual, 'PENDIENTE', 'RS', SYSDATE)");
                    using (OracleCommand cmdInsert = new OracleCommand(sqlInsert, conn))
                    {
                        cmdInsert.Parameters.Add(":nombreTienda", OracleDbType.Varchar2).Value = nombreTienda;
                        cmdInsert.Parameters.Add(":direccionIp", OracleDbType.Varchar2).Value = (object)direccionIp ?? DBNull.Value;
                        cmdInsert.Parameters.Add(":sbsNo", OracleDbType.Int32).Value = 5; // Perú
                        cmdInsert.Parameters.Add(":prismStoreNo", OracleDbType.Int32).Value = prismStoreNo;
                        cmdInsert.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDoc;
                        cmdInsert.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                        cmdInsert.Parameters.Add(":folioActual", OracleDbType.Decimal).Value = folioActual;

                        cmdInsert.ExecuteNonQuery();
                    }

                    WriteToFile("log", "SincronizarTiendasCorrelativo",
                        $"Tienda {prismStoreNo} insertada correctamente en PRISM");
                }
                WriteToFile("log", "SincronizarTiendasCorrelativo", "**************terminando proceso SincronizarTiendasCorrelativo**************");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "SincronizarTiendasCorrelativo", ex.ToString());
            }
            finally
            {
                conn?.Close();
                conn?.Dispose();
                tSincronizaTiendasCorrelativo.Start();
            }
        }

        private string ObtenerTokenAuthRS()
        {
            var client = new RestClient(strURLServicioTokenActualizaCorrelativo); // URL correcta
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", strURLServicioTokeAuthRS); // Basic auth
            request.AddHeader("Accept", "application/json");

            IRestResponse response = client.Execute(request);

            if (string.IsNullOrEmpty(response.Content))
                throw new Exception("Respuesta vacía al obtener token");

            var json = JsonDocument.Parse(response.Content);

            if (!json.RootElement.TryGetProperty("status", out var statusProp) || statusProp.GetString() != "ok")
                throw new Exception("Estado distinto de OK al obtener token");

            if (!json.RootElement.TryGetProperty("token", out var tokenProp))
                throw new Exception("Token no encontrado en la respuesta");

            return tokenProp.GetString();
        }


        private void SincronizarTiendasCorrelativoPRISM(object sender, ElapsedEventArgs args)
        {
            OracleConnection connTienda = null;
            OracleConnection connPrism = null;

            tSincronizaTiendasCorrelativoPRISM.Stop();

            try
            {
                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "********** Inicio sincronización correlativos PRISM **********");

                // 1) Conexión a BD TIENDA
                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    $"Conectando a la Base de Datos de la TIENDA | STORE_NO={strStoreNoTienda}"); //storeNoTienda

                connTienda = new OracleConnection(strCnnOra_rpt);
                connTienda.Open();

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "Conexión a la Base de Datos de la TIENDA exitosa");

                // 2) Obtener datos de la tienda
                string sqlTienda =
                    "SELECT s.STORE_NO, s.STORE_NAME, s.SERVER_ADDRESS " +
                    "FROM RPS.STORE s " +
                    "JOIN RPS.SUBSIDIARY sub ON sub.SID = s.SBS_SID " +
                    "WHERE sub.SBS_NO = 5 " +
                    "AND sub.SID = s.SBS_SID " +//dinamico
                    "AND s.STORE_NO = :storeNoTienda";//store_no

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "Buscando tienda en RPS.STORE por STORE_NO");

                int prismStoreNo;
                string nombreTienda;
                string ipTienda; //storeNoTienda

                using (OracleCommand cmdTienda = new OracleCommand(sqlTienda, connTienda))
                {
                    cmdTienda.Parameters.Add(":ipTienda", OracleDbType.Varchar2).Value = strStoreNoTienda; //storeNoTienda

                    using (OracleDataReader dr = cmdTienda.ExecuteReader())
                    {
                        if (!dr.Read())
                        {
                            WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                $"No se encontró tienda asociada a la STORE_NO {strStoreNoTienda}");//storeNoTienda
                            return;
                        }

                        prismStoreNo = Convert.ToInt32(dr["STORE_NO"]);
                        nombreTienda = dr["STORE_NAME"].ToString();
                        ipTienda = dr["SERVER_ADDRESS"].ToString();
                    }
                }

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    $"Tienda encontrada | PRISM_STORE_NO={prismStoreNo} | NOMBRE={nombreTienda} | IP={ipTienda}");

                // 3) Conexión PRISM 
                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    $"Conectando a la Base de Datos PRISM  | IP={strIpPrismDB}");

                string strCnnOra_Prism =
                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={strIpPrismDB})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";

                connPrism = new OracleConnection(strCnnOra_Prism);
                connPrism.Open();

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "Conexión a la Base de Datos PRISM  exitosa");

                // 4) Obtener correlativos desde tienda
                string sqlCorrelativos =
                "SELECT SERIE, FOLIO_ACTUAL, TIPO_DOC " +
                "FROM REPORTUSER.TKP_CORRELATIVO_DTE " +
                "WHERE TIPO_DOC IN ('03 Boleta Venta Cont','01 Factura de Cont.','07 NC de Cont.','09')";

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "Leyendo correlativos desde la Base de Datos de la TIENDA");

                using (OracleCommand cmdCorr = new OracleCommand(sqlCorrelativos, connTienda))
                using (OracleDataReader drCorr = cmdCorr.ExecuteReader())
                {
                    while (drCorr.Read())
                    {
                        string serie = drCorr["SERIE"].ToString();
                        long folioActual = Convert.ToInt64(drCorr["FOLIO_ACTUAL"]);
                        string tipoDoc = drCorr["TIPO_DOC"].ToString();

                        string tipoDocHQ;
                        if (tipoDoc.StartsWith("03")) tipoDocHQ = "BOLETA";
                        else if (tipoDoc.StartsWith("01")) tipoDocHQ = "FACTURA";
                        else if (tipoDoc.StartsWith("07")) tipoDocHQ = "NC";
                        else if (tipoDoc.StartsWith("09")) tipoDocHQ = "GUIA DESPACHO";
                        else continue;

                        WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                            $"Procesando tienda PRISM_STORE_NO={prismStoreNo} | DOC={tipoDocHQ}");

                        // 5) Verificar existencia en PRISM
                        string sqlExiste =
                            "SELECT ESTADO FROM REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                            "WHERE PRISM_STORE_NO = :storeNo " +
                            "AND TIPO_DOC = :tipoDoc " +
                            "AND ORIGEN = 'PRISM'";

                        string estadoExistente = null;

                        using (OracleCommand cmdExiste = new OracleCommand(sqlExiste, connPrism))
                        {
                            cmdExiste.Parameters.Add(":storeNo", OracleDbType.Int32).Value = prismStoreNo;
                            cmdExiste.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDocHQ;

                            using (OracleDataReader drExiste = cmdExiste.ExecuteReader())
                            {
                                if (drExiste.Read())
                                    estadoExistente = drExiste["ESTADO"].ToString();
                            }
                        }

                        if (estadoExistente != null)
                        {
                            if (estadoExistente.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase))
                            {
                                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                    $"Tienda {prismStoreNo} DOC={tipoDocHQ} en estado PENDIENTE, no se actualiza");
                                continue;
                            }

                            WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                $"Tienda {prismStoreNo} DOC={tipoDocHQ} existe y no está pendiente, se actualiza");

                            string sqlUpdate =
                                "UPDATE REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                                "SET SERIE = :serie, FOLIO_ACTUAL = :folio, ESTADO = 'FINALIZADO', FECHA_MODIFICACION = SYSDATE " +
                                "WHERE PRISM_STORE_NO = :storeNo " +
                                "AND TIPO_DOC = :tipoDoc " +
                                "AND ORIGEN = 'PRISM'";

                            using (OracleCommand cmdUpd = new OracleCommand(sqlUpdate, connPrism))
                            {
                                cmdUpd.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                                cmdUpd.Parameters.Add(":folio", OracleDbType.Decimal).Value = folioActual;
                                cmdUpd.Parameters.Add(":storeNo", OracleDbType.Int32).Value = prismStoreNo;
                                cmdUpd.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDocHQ;

                                cmdUpd.ExecuteNonQuery();
                            }

                            WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                $"Tienda {prismStoreNo} DOC={tipoDocHQ} ACTUALIZADA | SERIE={serie} | FOLIO={folioActual}");
                        }
                        else
                        {
                            WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                $"Tienda {prismStoreNo} DOC={tipoDocHQ} no existe, se inserta");

                            string sqlInsert =
                                "INSERT INTO REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                                "(TIENDA_NOMBRE, DIRECCION_IP, PRISM_STORE_NO, TIPO_DOC, SERIE, FOLIO_ACTUAL, ESTADO, ORIGEN, PRISM_SBS_NO, FECHA_MODIFICACION) " +
                                "VALUES (:nombre, :ip, :storeNo, :tipoDoc, :serie, :folio, 'FINALIZADO', 'PRISM', 5, SYSDATE)";

                            using (OracleCommand cmdIns = new OracleCommand(sqlInsert, connPrism))
                            {
                                cmdIns.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = nombreTienda;
                                cmdIns.Parameters.Add(":ip", OracleDbType.Varchar2).Value = ipTienda;
                                cmdIns.Parameters.Add(":storeNo", OracleDbType.Int32).Value = prismStoreNo;
                                cmdIns.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDocHQ;
                                cmdIns.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                                cmdIns.Parameters.Add(":folio", OracleDbType.Decimal).Value = folioActual;

                                cmdIns.ExecuteNonQuery();
                            }

                            WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                                $"Tienda {prismStoreNo} DOC={tipoDocHQ} insertada correctamente en PRISM");
                        }
                    }
                }

                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM",
                    "********** Fin sincronización correlativos PRISM **********");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "SincronizarTiendasCorrelativoPRISM", ex.ToString());
            }
            finally
            {
                connPrism?.Close();
                connTienda?.Close();
                connPrism?.Dispose();
                connTienda?.Dispose();
                tSincronizaTiendasCorrelativoPRISM.Start();
            }
        }

        private void ActualizaCorrelativoPRISM(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrism = null;   // ARPIS / PRISM CENTRAL
            OracleConnection connTienda = null;  // BD TIENDA (localhost)

            tActualizaCorrelativoPRISM.Stop();

            try
            {
                WriteToFile("log", "ActualizaCorrelativoPRISM",
                    "********** Inicio actualización correlativos PRISM **********");

                // ===============================
                // 1️⃣ CONEXIÓN PRISM (ARPIS)
                // ===============================
                WriteToFile("log", "ActualizaCorrelativoPRISM",
                    $"Conectando a Base de Datos PRISM | IP={strIpPrismDataBase}");

                string strCnnOra_Prism =
                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={strIpPrismDataBase})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";

                connPrism = new OracleConnection(strCnnOra_Prism);
                connPrism.Open();

                // ===============================
                // 2️⃣ LEER PENDIENTES PRISM (SOLO ESTA TIENDA)
                // ===============================
                string sqlPendientes =
                    "SELECT ID, TIPO_DOC, SERIE, FOLIO_ACTUAL " +
                    "FROM REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                    "WHERE ESTADO = 'PENDIENTE' " +
                    "AND ORIGEN = 'PRISM' " +
                    "AND PRISM_STORE_NO = :storeNo";

                WriteToFile("log", "ActualizaCorrelativoPRISM",
                    $"Buscando ESTADOS pendientes dentro de PRISM | STORE_NO={strStoreNoTiendaPrism}");

                DataTable dt = new DataTable();

                using (OracleDataAdapter da = new OracleDataAdapter(sqlPendientes, connPrism))
                {
                    da.SelectCommand.Parameters.Add(":storeNo", OracleDbType.Int32)
                        .Value = Int32.Parse(strStoreNoTiendaPrism);
                    da.Fill(dt);
                }

                if (dt.Rows.Count == 0)
                {
                    WriteToFile("log", "ActualizaCorrelativoPRISM",
                        "No existen correlativos PRISM pendientes para esta tienda");
                    return;
                }

                // ===============================
                // 3️⃣ CONEXIÓN BD TIENDA
                // ===============================
                WriteToFile("log", "ActualizaCorrelativoPRISM",
                    "Conectando a la Base de Datos de la TIENDA ");

                connTienda = new OracleConnection(strCnnOra_rpt);
                connTienda.Open();

                // ===============================
                // 4️⃣ PROCESAR CADA PENDIENTE
                // ===============================
                foreach (DataRow row in dt.Rows)
                {
                    decimal id = Convert.ToDecimal(row["ID"]);
                    string tipoDocPrism = row["TIPO_DOC"].ToString();
                    string serie = row["SERIE"].ToString();
                    long folio = Convert.ToInt64(row["FOLIO_ACTUAL"]);

                    // ===============================
                    // MAPEO INLINE TIPO_DOC PRISM → TKP
                    // ===============================
                    string tipoDocTkp;
                    switch (tipoDocPrism.Trim().ToUpper())
                    {
                        case "BOLETA":
                            tipoDocTkp = "03 Boleta Venta Cont";
                            break;
                        case "FACTURA":
                            tipoDocTkp = "01 Factura de Cont.";
                            break;
                        case "NC":
                            tipoDocTkp = "07 NC de Cont.";
                            break;
                        case "GUIA DESPACHO":
                            tipoDocTkp = "09";
                            break;
                        default:
                            WriteToFile("log", "ActualizaCorrelativoPRISM",
                                $"ERROR | Tipo documento PRISM no reconocido: {tipoDocPrism}");
                            continue;
                    }

                    WriteToFile("log", "ActualizaCorrelativoPRISM",
                        $"Procesando | DOC={tipoDocPrism} | MAP={tipoDocTkp} | SERIE={serie} | FOLIO={folio}");

                    // ===============================
                    // 5️⃣ UPDATE TKP_CORRELATIVO_DTE (TIENDA)
                    // ===============================
                    string sqlUpdTienda =
                        "UPDATE REPORTUSER.TKP_CORRELATIVO_DTE " +
                        "SET SERIE = :serie, " +
                        "    FOLIO_ACTUAL = :folio " +
                        "WHERE TIPO_DOC = :tipoDoc";

                    using (OracleCommand cmdUpdTienda = new OracleCommand(sqlUpdTienda, connTienda))
                    {
                        cmdUpdTienda.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                        cmdUpdTienda.Parameters.Add(":folio", OracleDbType.Decimal).Value = folio;
                        cmdUpdTienda.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDocTkp;

                        int filas = cmdUpdTienda.ExecuteNonQuery();

                        if (filas == 0)
                        {
                            WriteToFile("log", "ActualizaCorrelativoPRISM",
                                $"ERROR | No existe correlativo en tienda | DOC={tipoDocTkp}");
                            continue;
                        }

                        // ✅ COMMIT ORACLE (OBLIGATORIO)
                        using (OracleCommand cmdCommit = new OracleCommand("COMMIT", connTienda))
                        {
                            cmdCommit.ExecuteNonQuery();
                        }

                        WriteToFile("log", "ActualizaCorrelativoPRISM",
                            $"TKP_CORRELATIVO_DTE ACTUALIZADO | DOC={tipoDocTkp} | SERIE={serie} | FOLIO={folio} | FILAS={filas}");
                    }

                    // ===============================
                    // 6️⃣ MARCAR FINALIZADO EN PRISM
                    // ===============================
                    string sqlUpdPrism =
                        "UPDATE REPORTUSER.ARPIS_TD_MONITOR_FOLIOS_CONT " +
                        "SET ESTADO = 'FINALIZADO', FECHA_MODIFICACION = SYSDATE " +
                        "WHERE ID = :id " +
                        "AND ESTADO = 'PENDIENTE' " +
                        "AND ORIGEN = 'PRISM'";

                    using (OracleCommand cmdUpdPrism = new OracleCommand(sqlUpdPrism, connPrism))
                    {
                        cmdUpdPrism.Parameters.Add(":id", OracleDbType.Decimal).Value = id;
                        cmdUpdPrism.ExecuteNonQuery();
                    }

                    WriteToFile("log", "ActualizaCorrelativoPRISM",
                        $"ESTADO FINALIZADO DENTRO DE PRISM | ID={id}");
                }

                WriteToFile("log", "ActualizaCorrelativoPRISM",
                    "********** Fin actualización correlativos PRISM **********");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "ActualizaCorrelativoPRISM", ex.ToString());
            }
            finally
            {
                connTienda?.Close();
                connPrism?.Close();
                connTienda?.Dispose();
                connPrism?.Dispose();
                tActualizaCorrelativoPRISM.Start();
            }
        }

        // SINCRONIZA_CORRELATIVO_PRISM_CO
        private void SincronizaTiendasCorrelativoPrismColombia(object sender, ElapsedEventArgs args)
        {
            OracleConnection connHQ = null;
            OracleConnection connPrism = null;

            tSincronizaTiendasCorrelativoPrismColombia.Stop();

            try
            {
                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                    "********** Inicio sincronización correlativos PRISM Colombia **********");

                // ==========================================
                // 1️⃣ CONEXIÓN HQ PARA OBTENER TIENDAS
                // ==========================================
                connHQ = new OracleConnection(strCnnOra_rpt);
                connHQ.Open();

                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                    "Conectado a BD HQ para obtener tiendas");

                string sqlTiendas =
                    "SELECT * FROM (" +
                    " SELECT s.STORE_NO, s.STORE_NAME, s.SERVER_ADDRESS " +
                    " FROM RPS.STORE s " +
                    " JOIN RPS.SUBSIDIARY sub ON sub.SID = s.SBS_SID " +
                    " WHERE sub.SBS_NO = :sbsNoColombia " +
                    " AND NVL(TRIM(s.SERVER_ADDRESS),'X') <> 'X' " +
                    " ORDER BY s.STORE_NO ) " +
                    "WHERE ROWNUM <= :cantidadTiendas";

                using (OracleCommand cmdTiendas = new OracleCommand(sqlTiendas, connHQ))
                {
                    cmdTiendas.Parameters.Add(":sbsNoColombia", OracleDbType.Int32).Value = strSbsNoColombia;
                    cmdTiendas.Parameters.Add(":cantidadTiendas", OracleDbType.Int32).Value = strCantidadTiendasColombia;

                    using (OracleDataReader drTiendas = cmdTiendas.ExecuteReader())
                    {
                        while (drTiendas.Read())
                        {
                            int prismStoreNo = Convert.ToInt32(drTiendas["STORE_NO"]);
                            string nombreTienda = drTiendas["STORE_NAME"].ToString();
                            string ipTienda = drTiendas["SERVER_ADDRESS"].ToString();

                            WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                $"Procesando TIENDA | STORE_NO={prismStoreNo} | NOMBRE={nombreTienda} | IP={ipTienda}");

                            OracleConnection connTienda = null;

                            try
                            {
                                // ==========================================
                                // 2️⃣ CONEXIÓN DINÁMICA A TIENDA
                                // ==========================================
                                string strCnnTienda =
                                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={ipTienda})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=rps;Password=s3ku01a;";

                                connTienda = new OracleConnection(strCnnTienda);
                                connTienda.Open();

                                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                    $"Conectado a tienda {prismStoreNo}");

                                // ==========================================
                                // 3️⃣ CONEXIÓN PRISM CENTRAL
                                // ==========================================
                                if (connPrism == null)
                                {
                                    string strCnnOra_Prism =
                                        $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={strIpPrismDBColombia})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";

                                    connPrism = new OracleConnection(strCnnOra_Prism);
                                    connPrism.Open();

                                    WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                        "Conectado a PRISM");
                                }

                                // ==========================================
                                // 4️⃣ LEER CORRELATIVOS DE TIENDA
                                // ==========================================
                                string sqlCorrelativos =
                                    "SELECT SERIE_FACTURA, SERIE_NC, SERIE_BOLETA, " +
                                    "FOLIO_FINAL_FACTURA, FOLIO_FINAL_NC, FOLIO_FINAL_BOLETA " +
                                    "FROM REPORTUSER.ARPIS_TD_MONITOR_TIENDAS " +
                                    "WHERE PRISM_STORE_NO = :storeNo " +
                                    "AND PRISM_SBS_NO = :sbsNo";

                                using (OracleCommand cmdCorr = new OracleCommand(sqlCorrelativos, connTienda))
                                {
                                    cmdCorr.Parameters.Add(":storeNo", OracleDbType.Int32).Value = prismStoreNo;
                                    cmdCorr.Parameters.Add(":sbsNo", OracleDbType.Int32).Value = strSbsNoColombia;

                                    using (OracleDataReader drCorr = cmdCorr.ExecuteReader())
                                    {
                                        if (!drCorr.Read())
                                        {
                                            WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                                $"No existen correlativos para tienda {prismStoreNo}");
                                            continue;
                                        }

                                        var docs = new[]
                                        {
                                    new { Tipo="FACTURA", Serie=drCorr["SERIE_FACTURA"].ToString(), Folio=Convert.ToInt64(drCorr["FOLIO_FINAL_FACTURA"]) },
                                    new { Tipo="NC", Serie=drCorr["SERIE_NC"].ToString(), Folio=Convert.ToInt64(drCorr["FOLIO_FINAL_NC"]) },
                                    new { Tipo="BOLETA", Serie=drCorr["SERIE_BOLETA"].ToString(), Folio=Convert.ToInt64(drCorr["FOLIO_FINAL_BOLETA"]) }
                                };

                                        foreach (var doc in docs)
                                        {
                                            WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                                $"Procesando DOC={doc.Tipo} | TIENDA={prismStoreNo}");

                                            string sqlUpdate =
                                                $"UPDATE REPORTUSER.ARPIS_TD_MONITOR_TIENDAS SET " +
                                                $"{(doc.Tipo == "FACTURA" ? "SERIE_FACTURA" : doc.Tipo == "NC" ? "SERIE_NC" : "SERIE_BOLETA")} = :serie, " +
                                                $"{(doc.Tipo == "FACTURA" ? "FOLIO_FINAL_FACTURA" : doc.Tipo == "NC" ? "FOLIO_FINAL_NC" : "FOLIO_FINAL_BOLETA")} = :folio, " +
                                                "ESTADO='FINALIZADO', FECHA_MODIFICACION=SYSDATE " +
                                                "WHERE PRISM_STORE_NO=:storeNo AND PRISM_SBS_NO=:sbsNo";

                                            using (OracleCommand cmdUpd = new OracleCommand(sqlUpdate, connPrism))
                                            {
                                                cmdUpd.Parameters.Add(":serie", OracleDbType.Varchar2).Value = doc.Serie;
                                                cmdUpd.Parameters.Add(":folio", OracleDbType.Decimal).Value = doc.Folio;
                                                cmdUpd.Parameters.Add(":storeNo", OracleDbType.Int32).Value = prismStoreNo;
                                                cmdUpd.Parameters.Add(":sbsNo", OracleDbType.Int32).Value = strSbsNoColombia;

                                                cmdUpd.ExecuteNonQuery();
                                            }

                                            WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                                $"Actualizado DOC={doc.Tipo} | TIENDA={prismStoreNo} | SERIE={doc.Serie} | FOLIO={doc.Folio}");
                                        }
                                    }
                                }
                            }
                            catch (OracleException oex)
                            {
                                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                                    $"ERROR TIENDA {prismStoreNo} | ORA-{oex.Number} {oex.Message}");
                            }
                            finally
                            {
                                connTienda?.Close();
                                connTienda?.Dispose();
                            }
                        }
                    }
                }

                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia",
                    "********** Fin sincronización correlativos PRISM Colombia **********");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "SincronizarTiendasCorrelativoPrismColombia", ex.ToString());
            }
            finally
            {
                connHQ?.Close();
                connPrism?.Close();

                connHQ?.Dispose();
                connPrism?.Dispose();

                tSincronizaTiendasCorrelativoPrismColombia.Start();
            }
        }

        private void ActualizaCorrelativoPrismColombia(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrism = null;
            OracleConnection connHQ = null;

            tActualizaCorrelativoPrismColombia.Stop();

            try
            {
                WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                    "********** Inicio actualización correlativos PRISM Colombia **********");

                // ===============================
                // 1️⃣ CONEXIÓN PRISM (ARPIS)
                // ===============================
                string strCnnOraPrism =
                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={strIpPrismDBActualizaColombia})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=sys;Password=ka8to0;";

                connPrism = new OracleConnection(strCnnOraPrism);
                connPrism.Open();

                // ===============================
                // 2️⃣ CONEXIÓN HQ PARA OBTENER TIENDAS
                // ===============================
                connHQ = new OracleConnection(strCnnOra_rpt);
                connHQ.Open();

                string sqlTiendas =
                    "SELECT * FROM (" +
                    " SELECT s.STORE_NO, s.STORE_NAME, s.SERVER_ADDRESS " +
                    " FROM RPS.STORE s " +
                    " JOIN RPS.SUBSIDIARY sub ON sub.SID = s.SBS_SID " +
                    " WHERE sub.SBS_NO = :sbsNo " +
                    " AND NVL(TRIM(s.SERVER_ADDRESS),'X') <> 'X' " +
                    " ORDER BY s.STORE_NO ) " +
                    "WHERE ROWNUM <= :cantidad";

                using (OracleCommand cmdTiendas = new OracleCommand(sqlTiendas, connHQ))
                {
                    cmdTiendas.Parameters.Add(":sbsNo", OracleDbType.Int32).Value = Int32.Parse(strSbsNoActualizaColombia);
                    cmdTiendas.Parameters.Add(":cantidad", OracleDbType.Int32).Value = Int32.Parse(strCantidadTiendasActualizaColombia);

                    using (OracleDataReader drTiendas = cmdTiendas.ExecuteReader())
                    {
                        while (drTiendas.Read())
                        {
                            int storeNo = Convert.ToInt32(drTiendas["STORE_NO"]);
                            string ipTienda = drTiendas["SERVER_ADDRESS"].ToString();

                            WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                $"Procesando TIENDA {storeNo} | IP={ipTienda}");

                            OracleConnection connTienda = null;

                            try
                            {
                                // ===============================
                                // 3️⃣ CONEXIÓN BD TIENDA
                                // ===============================
                                string strCnnTienda =
                                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={ipTienda})(PORT=1521)))(CONNECT_DATA=(SERVICE_NAME=rproods)));User ID=rps;Password=s3ku01a;";

                                connTienda = new OracleConnection(strCnnTienda);
                                connTienda.Open();

                                // ===============================
                                // 4️⃣ LEER PENDIENTES PRISM
                                // ===============================
                                string sqlPendientes =
                                    "SELECT ID, TIPO_DOC, SERIE, FOLIO_ACTUAL " +
                                    "FROM REPORTUSER.ARPIS_TD_MONITOR_TIENDAS " +
                                    "WHERE ESTADO = 'PENDIENTE' " +
                                    "AND PRISM_STORE_NO = :storeNo " +
                                    "AND PRISM_SBS_NO = :sbsNo";

                                DataTable dt = new DataTable();

                                using (OracleDataAdapter da = new OracleDataAdapter(sqlPendientes, connPrism))
                                {
                                    da.SelectCommand.Parameters.Add(":storeNo", OracleDbType.Int32).Value = storeNo;
                                    da.SelectCommand.Parameters.Add(":sbsNo", OracleDbType.Int32).Value = Int32.Parse(strSbsNoActualizaColombia);
                                    da.Fill(dt);
                                }

                                if (dt.Rows.Count == 0)
                                {
                                    WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                        $"No existen pendientes para tienda {storeNo}");
                                    continue;
                                }

                                // ===============================
                                // 5️⃣ PROCESAR PENDIENTES
                                // ===============================
                                foreach (DataRow row in dt.Rows)
                                {
                                    decimal id = Convert.ToDecimal(row["ID"]);
                                    string tipoDocPrism = row["TIPO_DOC"].ToString();
                                    string serie = row["SERIE"].ToString();
                                    long folio = Convert.ToInt64(row["FOLIO_ACTUAL"]);

                                    string tipoDocTkp;

                                    switch (tipoDocPrism.Trim().ToUpper())
                                    {
                                        case "BOLETA":
                                            tipoDocTkp = "03 Boleta Venta Cont";
                                            break;

                                        case "FACTURA":
                                            tipoDocTkp = "01 Factura de Cont.";
                                            break;

                                        case "NC":
                                            tipoDocTkp = "07 NC de Cont.";
                                            break;

                                        default:
                                            WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                                $"ERROR Tipo documento no reconocido {tipoDocPrism}");
                                            continue;
                                    }

                                    WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                        $"DOC={tipoDocPrism} | SERIE={serie} | FOLIO={folio}");

                                    // ===============================
                                    // 6️⃣ UPDATE TKP_CORRELATIVO_DTE
                                    // ===============================
                                    string sqlUpdTienda =
                                        "UPDATE REPORTUSER.TKP_CORRELATIVO_DTE " +
                                        "SET SERIE = :serie, FOLIO_ACTUAL = :folio " +
                                        "WHERE TIPO_DOC = :tipoDoc";

                                    using (OracleCommand cmdUpdTienda = new OracleCommand(sqlUpdTienda, connTienda))
                                    {
                                        cmdUpdTienda.Parameters.Add(":serie", OracleDbType.Varchar2).Value = serie;
                                        cmdUpdTienda.Parameters.Add(":folio", OracleDbType.Decimal).Value = folio;
                                        cmdUpdTienda.Parameters.Add(":tipoDoc", OracleDbType.Varchar2).Value = tipoDocTkp;

                                        int filas = cmdUpdTienda.ExecuteNonQuery();

                                        if (filas == 0)
                                        {
                                            WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                                $"No existe correlativo en tienda {storeNo}");
                                            continue;
                                        }

                                        using (OracleCommand cmdCommit = new OracleCommand("COMMIT", connTienda))
                                        {
                                            cmdCommit.ExecuteNonQuery();
                                        }
                                    }

                                    // ===============================
                                    // 7️⃣ FINALIZAR EN PRISM
                                    // ===============================
                                    string sqlUpdPrism =
                                        "UPDATE REPORTUSER.ARPIS_TD_MONITOR_TIENDAS " +
                                        "SET ESTADO='FINALIZADO', FECHA_MODIFICACION=SYSDATE " +
                                        "WHERE ID=:id AND ESTADO='PENDIENTE'";

                                    using (OracleCommand cmdUpdPrism = new OracleCommand(sqlUpdPrism, connPrism))
                                    {
                                        cmdUpdPrism.Parameters.Add(":id", OracleDbType.Decimal).Value = id;
                                        cmdUpdPrism.ExecuteNonQuery();
                                    }

                                    WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                        $"FINALIZADO EN PRISM | ID={id}");
                                }
                            }
                            catch (Exception exTienda)
                            {
                                WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                                    $"ERROR TIENDA {storeNo} | {exTienda}");
                            }
                            finally
                            {
                                connTienda?.Close();
                                connTienda?.Dispose();
                            }
                        }
                    }
                }

                WriteToFile("log", "ActualizaCorrelativoPrismColombia",
                    "********** Fin actualización correlativos PRISM Colombia **********");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "ActualizaCorrelativoPrismColombia", ex.ToString());
            }
            finally
            {
                connPrism?.Close();
                connHQ?.Close();
                connPrism?.Dispose();
                connHQ?.Dispose();
                tActualizaCorrelativoPrismColombia.Start();
            }
        }

        //servicio ENTREGA JSON EP-03
        private void EnviaJsonVentaOms(object sender, ElapsedEventArgs args)
        {
            OracleConnection conn = null;
            OracleConnection connLog = null;

            tEnviaJsonVentaOms.Stop();

            string sidProcesado = "";
            string jsonGenerado = "";
            string jsonGeneradoFinal = "";
            string respuestaEndpoint = "";
            string estadoFinal = "ERROR";
            string errorMsg = "";
            string folioDoc = "";

            int intentosActuales = 0;
            int limiteIntentos = int.Parse(strLimiteIntentosEnvio);

            try
            {
                WriteToFile("log", "EnviaJsonVentaOms",
                    "********** Inicio proceso EnviaJsonDesdeSP **********");

                conn = new OracleConnection(strCnnOra_rpt);
                conn.Open();

                // =========================
                // 1. LLAMAR SP
                // =========================
                using (OracleCommand cmd = new OracleCommand("REPORTUSER.PROC_INSERTA_VENTA_OMS", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.BindByName = true;
                    cmd.CommandTimeout = 180;

                    // Crear parámetro OUT
                    var pRespuestaParam = new OracleParameter("P_RESPUESTA", OracleDbType.Clob, ParameterDirection.Output);
                    cmd.Parameters.Add(pRespuestaParam);

                    cmd.ExecuteNonQuery();

                    // Leer valor devuelto
                    if (pRespuestaParam.Value != null && pRespuestaParam.Value is OracleClob clob && !clob.IsNull)
                    {
                        string pRespuesta = clob.Value;
                        WriteToFile("log", "EnviaJsonVentaOms", $"SP P_RESPUESTA: {pRespuesta}");

                        // Opcional: si quieres setear el estadoFinal directamente desde el SP
                        if (pRespuesta.Contains("\"ok\":false"))
                        {
                            estadoFinal = "ERROR";
                            errorMsg = pRespuesta;
                        }
                    }
                }

                // =========================
                // 2. OBTENER 1 PENDIENTE
                // =========================
                string sqlGet = @"
        SELECT SID, JSON_ENVIO
        FROM REPORTUSER.TKPY_INSERTA_VENTA_OMS
        WHERE ESTADO = 'PENDIENTE'
        AND NVL(INTENTOS,0) < :limite
        ORDER BY FECHA_CREACION
        FETCH FIRST 1 ROWS ONLY";

                using (OracleCommand cmdGet = new OracleCommand(sqlGet, conn))
                {
                    cmdGet.Parameters.Add(":limite", OracleDbType.Int32).Value = limiteIntentos;

                    using (OracleDataReader dr = cmdGet.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            sidProcesado = dr["SID"]?.ToString();

                            if (dr["JSON_ENVIO"] != DBNull.Value)
                            {
                                if (dr["JSON_ENVIO"] is OracleClob clob && !clob.IsNull)
                                {
                                    jsonGenerado = clob.Value;
                                }
                                else
                                {
                                    jsonGenerado = dr["JSON_ENVIO"].ToString();
                                }
                            }
                            else
                            {
                                jsonGenerado = "";
                            }
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(sidProcesado))
                {
                    WriteToFile("log", "EnviaJsonVentaOms", "No hay pendientes");
                    return;
                }

                // =========================
                // 3. CONTROL DE INTENTOS
                // =========================
                string sqlIntentos = @"
        SELECT NVL(MAX(INTENTOS),0)
        FROM REPORTUSER.TKPY_INSERTA_VENTA_OMS
        WHERE SID = :sid";

                using (OracleCommand cmdIntentos = new OracleCommand(sqlIntentos, conn))
                {
                    cmdIntentos.Parameters.Add(":sid", OracleDbType.Varchar2).Value = sidProcesado;
                    intentosActuales = Convert.ToInt32(cmdIntentos.ExecuteScalar() ?? 0);
                }

                if (intentosActuales >= limiteIntentos)
                {
                    WriteToFile("log", "EnviaJsonVentaOms",
                        $"SID {sidProcesado} alcanzó límite de intentos: {intentosActuales}");
                    return;
                }

                // =========================
                // 4. VALIDAR JSON
                // =========================
                if (string.IsNullOrWhiteSpace(jsonGenerado))
                {
                    WriteToFile("log", "EnviaJsonVentaOms", "JSON vacío");
                    return;
                }

                if (jsonGenerado.Contains("\"ok\":false"))
                {
                    estadoFinal = "ERROR";
                    errorMsg = "SP devolvió ok:false";
                }
                else
                {
                    try
                    {
                        jsonGeneradoFinal = jsonGenerado;

                        jsonGeneradoFinal = RemoverCampoOk(jsonGeneradoFinal);

                        folioDoc = ObtenerFolioDesdeJson(jsonGeneradoFinal);

                        string splitError;
                        jsonGeneradoFinal = SplitItemsPorTienda_Note8(jsonGeneradoFinal, out splitError);

                        // =========================
                        // SIMULACION SOAP
                        // =========================
                        try
                        {
                            string respuestaSoap =
        @"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
<soap:Body>
<getLinkPDFResponse xmlns=""http://tempuri.org/"">
<getLinkPDFResult>
<Estatus>0</Estatus>
<MsgEstatus>https://dte.arpis.cl/gsiadminweb/PRUEBASOAP</MsgEstatus>
</getLinkPDFResult>
</getLinkPDFResponse>
</soap:Body>
</soap:Envelope>";

                            XmlDocument xml = new XmlDocument();
                            xml.LoadXml(respuestaSoap);

                            XmlNamespaceManager ns = new XmlNamespaceManager(xml.NameTable);
                            ns.AddNamespace("ns", "http://tempuri.org/");

                            var nodo = xml.SelectSingleNode("//ns:MsgEstatus", ns);

                            if (nodo != null)
                                jsonGeneradoFinal = jsonGeneradoFinal.Replace("P_URL", nodo.InnerText);
                        }
                        catch (Exception ex)
                        {
                            estadoFinal = "ERROR";
                            errorMsg = ex.Message;
                        }

                        // =========================
                        // ENVIO ENDPOINT
                        // =========================
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(strUrlServicioVentaPOS))
                            {
                                var client = new RestClient(strUrlServicioVentaPOS);
                                var request = new RestRequest(Method.POST);

                                request.AddHeader("Content-Type", "application/json");

                                if (!string.IsNullOrWhiteSpace(strTokenServicioVentaPOS))
                                    request.AddHeader("Authorization", strTokenServicioVentaPOS);

                                request.AddParameter("application/json", jsonGeneradoFinal, ParameterType.RequestBody);

                                var response = client.Execute(request);

                                respuestaEndpoint = response.Content ?? "";
                                errorMsg = response.ErrorMessage ?? "";

                                if (response.StatusCode == HttpStatusCode.OK ||
                                    response.StatusCode == HttpStatusCode.Created)
                                {
                                    try
                                    {
                                        var jsonResp = JsonDocument.Parse(respuestaEndpoint);

                                        string responseCode = "";

                                        if (jsonResp.RootElement.TryGetProperty("response_code", out JsonElement rc))
                                            responseCode = rc.GetString();

                                        if (responseCode == "00")
                                            estadoFinal = "FINALIZADO";
                                        else
                                            estadoFinal = "ERROR";
                                    }
                                    catch
                                    {
                                        estadoFinal = "ERROR";
                                        errorMsg = "No se pudo parsear response del endpoint";
                                    }
                                }
                                else
                                {
                                    estadoFinal = "ERROR";
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            estadoFinal = "ERROR";
                            errorMsg = ex.Message;
                        }
                    }
                    catch (Exception ex)
                    {
                        estadoFinal = "ERROR";
                        errorMsg = ex.Message;
                    }
                }

                // =========================
                // 5. UPDATE FINAL
                // =========================
                connLog = new OracleConnection(strCnnOra_rpt);
                connLog.Open();

                string sqlUpd =
                "UPDATE REPORTUSER.TKPY_INSERTA_VENTA_OMS SET " +
                "JSON_ENVIO = :json, " +
                "ESTADO = :estado, " +
                "RESPUESTA = :resp, " +
                "FECHA_MODIFICACION = SYSDATE, " +
                "INTENTOS = NVL(INTENTOS,0) + 1 " +
                "WHERE SID = :sid";

                using (OracleCommand cmdUpd = new OracleCommand(sqlUpd, connLog))
                {
                    cmdUpd.BindByName = true;

                    string jsonParaGuardar = !string.IsNullOrWhiteSpace(jsonGeneradoFinal)
                        ? jsonGeneradoFinal
                        : jsonGenerado;

                    cmdUpd.Parameters.Add(":sid", OracleDbType.Varchar2).Value = sidProcesado;
                    cmdUpd.Parameters.Add(":json", OracleDbType.Clob).Value = (object)jsonParaGuardar ?? DBNull.Value;
                    cmdUpd.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estadoFinal;
                    cmdUpd.Parameters.Add(":resp", OracleDbType.Clob).Value =
                        (object)(respuestaEndpoint ?? errorMsg) ?? DBNull.Value;

                    int filas = cmdUpd.ExecuteNonQuery();

                    if (filas == 0)
                    {
                        WriteToFile("log", "EnviaJsonVentaOms",
                            $"WARNING: No se actualizó SID {sidProcesado}");
                    }
                }

                WriteToFile("log", "EnviaJsonVentaOms",
                    $"FIN | SID={sidProcesado} | ESTADO={estadoFinal}");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "EnviaJsonVentaOms", ex.ToString());
            }
            finally
            {
                connLog?.Close();
                conn?.Close();
                tEnviaJsonVentaOms.Start();
            }
        }

        // CUPON FUNCIONARIOS

        /*private void ProcesaCuponFuncionarios(object sender, ElapsedEventArgs args)
        {
            OracleConnection conn = null;

            tCuponFuncionarios.Stop();

            try
            {
                WriteToFile("log", "CuponFuncionarios",
                    "********** Inicio proceso ProcesaCuponFuncionarios **********");

                // 0) Conexión
                conn = new OracleConnection(strCnnOra_rpt);
                conn.Open();

                // 1) Traer pendientes (STUB: DUAL)
                //    Reemplaza por tu SELECT real a la tabla que PRISM “guarde” o staging.
                List<SolicitudCuponFuncionario> pendientes = ObtenerPendientesCuponStub(conn);

                if (pendientes.Count == 0)
                {
                    WriteToFile("log", "CuponFuncionarios", "No hay solicitudes pendientes");
                    return;
                }

                // 2) Procesar 1 a 1
                foreach (var sol in pendientes)
                {
                    string estadoFinal = "ERROR";
                    string respuestaFinal = "";

                    try
                    {
                        WriteToFile("log", "CuponFuncionarios",
                            $"Procesando | ID={sol.IdSolicitud} | EMPLOYEE={sol.EmployeeId} | MONTO={sol.MontoDescuento} | APLICA={sol.AplicaDescuento}");

                        // 2.1 Validar “marca/flag” (si no aplica, se marca y se corta)
                        if (!sol.AplicaDescuento)
                        {
                            estadoFinal = "SIN_DESCUENTO";
                            respuestaFinal = "Funcionario sin marca de descuento (flag = false)";
                            WriteToFile("log", "CuponFuncionarios", respuestaFinal);

                            MarcarSolicitudProcesadaStub(conn, sol, estadoFinal, respuestaFinal);
                            continue;
                        }

                        // 2.2 Consultar saldo disponible (STUB por ahora)
                        decimal saldoDisponible = ObtenerSaldoFuncionarioStub(conn, sol.EmployeeId);

                        WriteToFile("log", "CuponFuncionarios",
                            $"Saldo EMPLOYEE={sol.EmployeeId}: {saldoDisponible}");

                        // 2.3 Validar saldo
                        if (saldoDisponible < sol.MontoDescuento)
                        {
                            estadoFinal = "SIN_SALDO";
                            respuestaFinal = $"Saldo insuficiente. Disponible={saldoDisponible}, Requerido={sol.MontoDescuento}";
                            WriteToFile("log", "CuponFuncionarios", respuestaFinal);

                            MarcarSolicitudProcesadaStub(conn, sol, estadoFinal, respuestaFinal);
                            continue;
                        }

                        // 2.4 Confirmar consumo (STUB)
                        bool ok = ConfirmarConsumoStub(conn, sol, saldoDisponible, out string respConsumo);

                        if (ok)
                        {
                            estadoFinal = "OK";
                            respuestaFinal = respConsumo;
                        }
                        else
                        {
                            estadoFinal = "ERROR";
                            respuestaFinal = respConsumo;
                        }

                        // 2.5 Marcar procesado (clave para que NO sea infinito)
                        MarcarSolicitudProcesadaStub(conn, sol, estadoFinal, respuestaFinal);

                        WriteToFile("log", "CuponFuncionarios",
                            $"Finalizado | ID={sol.IdSolicitud} | ESTADO={estadoFinal}");
                    }
                    catch (Exception exItem)
                    {
                        estadoFinal = "ERROR";
                        respuestaFinal = exItem.Message;

                        WriteToFile("log", "CuponFuncionarios",
                            $"ERROR | ID={sol.IdSolicitud} => {exItem}");

                        // igual marcamos para que no quede infinito (en real podrías sumar INTENTOS)
                        MarcarSolicitudProcesadaStub(conn, sol, estadoFinal, respuestaFinal);
                    }
                }

                WriteToFile("log", "CuponFuncionarios",
                    "********** Fin proceso ProcesaCuponFuncionarios **********");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "CuponFuncionarios", ex.ToString());
            }
            finally
            {
                conn?.Close();
                conn?.Dispose();
                tCuponFuncionarios.Start();
            }




        }*/


        private void EnviaClienteCordial2(object sender, ElapsedEventArgs args)
        {


            System.Net.ServicePointManager.ServerCertificateValidationCallback =
            (sender2, certificate, chain, sslPolicyErrors) => true;
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;
            string resultado_proc = null;

            tEnviaContactoCordial.Stop();

            try
            {
                WriteToFile("log", "EnviaClienteCordial", "*********************************************");
                WriteToFile("log", "EnviaClienteCordial", "Inicio Proceso integracion cliente cordial");
                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();



                strSql = "SELECT * FROM REPORTUSER.TKPY_MENSAJE_CORDIAL " +
                          "WHERE ESTADO = 'PENDIENTE' AND TIPO_REGISTRO = 'CLIENTE' AND ROWNUM <= :max";
                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosEnviaContactoCordial);
                    WriteToFile("Log", "EnviaClienteCordial", strSql);
                    da.Fill(oDtDoc); // Aquí llenas el DataTable
                }


                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaClienteCordial", "No existen nuevos clientes para informar");
                    WriteToFile("log", "EnviaClienteCordial", "*********************************************");

                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string sid = oDrDoc["SID"].ToString();
                    WriteToFile("log", "EnviaClienteCordial", "Cliente a procesar : " + sid);


                    // 1) Ejecutar el procedimiento que prepara las ventas
                    try
                    {
                        using (var cmdSp = new OracleCommand("REPORTUSER.PROC_ARMA_JSON_CONTACTO", connPrincipal))
                        {
                            cmdSp.CommandType = CommandType.StoredProcedure;
                            cmdSp.BindByName = true;
                            cmdSp.CommandTimeout = 180;
                            cmdSp.Parameters.Add("P_DOC_SID", OracleDbType.Int64).Value = sid;

                            var pResult = new OracleParameter("P_RESPUESTA", OracleDbType.Varchar2, 4000)
                            { Direction = ParameterDirection.Output };

                            cmdSp.Parameters.Add(pResult);
                            cmdSp.ExecuteNonQuery();
                            resultado_proc = pResult.Value?.ToString();
                        }

                        WriteToFile("log", "EnviaClienteCordial", "Respuesta procedimiento : " + resultado_proc);

                    }
                    catch (Exception exSp)
                    {
                        WriteToFile("log", "EnviaClienteCordial", "Ocurrio un error al ejecutar procedimiento  para el sid  : " + sid + " , Respuesta proc:  " + resultado_proc);


                        OracleCommand cmdUpdate = new OracleCommand(
                                    "UPDATE REPORTUSER.TKPY_MENSAJE_CORDIAL " +
                                    "SET ESTADO = :estado, RESPUESTA = :respuesta, JSON_ENVIO = :json_envio, FECHA_MODIFICACION = SYSDATE " +
                                    "WHERE SID = :sid", connPrincipal);


                        cmdUpdate.Parameters[":estado"].Value = "ERROR";
                        cmdUpdate.Parameters[":respuesta"].Value = exSp.Message;
                        cmdUpdate.Parameters[":json_envio"].Value = (object)resultado_proc ?? DBNull.Value;
                        cmdUpdate.Parameters[":sid"].Value = Convert.ToInt64(sid);
                        cmdUpdate.ExecuteNonQuery();

                        WriteToFile("log", "EnviaClienteCordial", "Registro actualizado con error sid  : " + sid);

                        continue;
                    }

                    WriteToFile("log", "EnviaClienteCordial", "Llamando servicio " + strURLServicioEnviaContactoCordial);
                    WriteToFile("log", "EnviaClienteCordial", "json por enviar " + resultado_proc);


                    /*
                     
                   var client = new RestClient(strURLServicioEnviaContactoCordial);
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", strPasswordServicioEnviaContactoCordial);
                    request.AddParameter("application/json", resultado_proc, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);
                     
                     */
                    var client = new RestClient(strURLServicioEnviaContactoCordial);
                    var request = new RestRequest(Method.POST);

                    string auth = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes($"{strUserServicioEnviaContactoCordial}:{strPasswordServicioEnviaContactoCordial}")
                    );

                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", "Basic " + auth);
                    request.AddParameter("application/json", resultado_proc, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "EnviaClienteCordial", "Respuesta servicio: Status " + response.StatusCode + " | Código :  " + (int)response.StatusCode + " | Contenido " + response.Content);
                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        bool estado;

                        WriteToFile("log", "EnviaClienteCordial", "Procesando respuesta ");
                        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var payload = JsonSerializer.Deserialize<EndpointResponse>(respuesta, opts);
                        estado = payload.success;
                        string estado_actualizar;

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();
                        try
                        {

                            if (estado)
                            {

                                estado_actualizar = "FINALIZADO";
                            }
                            else
                            {
                                estado_actualizar = "ERROR";
                            }


                            WriteToFile("log", "EnviaClienteCordial", "ejecutando Update ");
                            string qryUpdate = " UPDATE REPORTUSER.TKPY_MENSAJE_CORDIAL SET JSON_ENVIO =:json  ,ESTADO =:estado,RESPUESTA=:respuesta , FECHA_MODIFICACION = SYSDATE WHERE SID = :sid ";
                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);

                            cmdUpdate.Parameters.Add(":json", OracleDbType.Varchar2).Value = resultado_proc;
                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado_actualizar;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                            cmdUpdate.ExecuteNonQuery();
                            WriteToFile("log", "EnviaClienteCordial", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "EnviaClienteCordial", "Excepción: \r\n" + ex2.ToString());

                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }

                    }
                }

                WriteToFile("log", "EnviaClienteCordial", "Fin envio Clientes cordial");
                WriteToFile("log", "EnviaClienteCordial", "*********************************************");


            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);

            }
            finally
            {
                connPrincipal.Close();
                connPrincipal.Dispose();
                tEnviaContactoCordial.Start();
            }

        }

        private void EnviaVentaCordial(object sender, ElapsedEventArgs args)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            System.Net.ServicePointManager.ServerCertificateValidationCallback =
                (sender2, certificate, chain, sslPolicyErrors) => true;

            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;
            string resultado_proc = null;

            tProcesaDocumento.Stop();

            try
            {
                WriteToFile("log", "VENTA_CORDIAL", "*********************************************");
                WriteToFile("log", "VENTA_CORDIAL", "Inicio Proceso integracion venta cordial");

                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                strSql = "SELECT * FROM REPORTUSER.TKPY_MENSAJE_CORDIAL " +
                         "WHERE ESTADO = 'PENDIENTE' AND TIPO_REGISTRO = 'VENTA' AND ROWNUM <= :max";

                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32)
                      .Value = int.Parse(strCantidadRegistrosEnviaVentaCordial);
                    WriteToFile("Log", "VENTA_CORDIAL", strSql);
                    da.Fill(oDtDoc);
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "VENTA_CORDIAL", "No existen nuevas ventas para informar");
                    WriteToFile("log", "VENTA_CORDIAL", "*********************************************");
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string respuesta = string.Empty;
                    string sid = oDrDoc["SID"].ToString();
                    WriteToFile("log", "VENTA_CORDIAL", "Venta a procesar : " + sid);

                    // 1) Ejecutar el procedimiento que prepara la venta
                    try
                    {
                        using (var cmdSp = new OracleCommand("REPORTUSER.PROC_INSERTA_VENTA_CORDIAL", connPrincipal))
                        {
                            cmdSp.CommandType = CommandType.StoredProcedure;
                            cmdSp.BindByName = true;
                            cmdSp.CommandTimeout = 180;
                            cmdSp.Parameters.Add("P_DOC_SID", OracleDbType.Int64).Value = sid;

                            var pResult = new OracleParameter("P_RESPUESTA", OracleDbType.Varchar2, 4000)
                            { Direction = ParameterDirection.Output };

                            cmdSp.Parameters.Add(pResult);
                            cmdSp.ExecuteNonQuery();
                            resultado_proc = pResult.Value?.ToString();
                        }

                        WriteToFile("log", "VENTA_CORDIAL", "Respuesta procedimiento : " + resultado_proc);
                    }
                    catch (Exception exSp)
                    {
                        WriteToFile("log", "VENTA_CORDIAL", "Ocurrio un error al ejecutar procedimiento para el sid : " + sid + " , Respuesta proc: " + resultado_proc);

                        OracleCommand cmdUpdateErr = new OracleCommand(
                            "UPDATE REPORTUSER.TKPY_MENSAJE_CORDIAL " +
                            "SET ESTADO = :estado, RESPUESTA = :respuesta, JSON_ENVIO = :json_envio, FECHA_MODIFICACION = SYSDATE " +
                            "WHERE SID = :sid", connPrincipal);

                        cmdUpdateErr.Parameters.Add(":estado", OracleDbType.Varchar2).Value = "ERROR";
                        cmdUpdateErr.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = exSp.Message;
                        cmdUpdateErr.Parameters.Add(":json_envio", OracleDbType.Clob).Value = (object)resultado_proc ?? DBNull.Value;
                        cmdUpdateErr.Parameters.Add(":sid", OracleDbType.Int64).Value = Convert.ToInt64(sid);
                        cmdUpdateErr.ExecuteNonQuery();

                        WriteToFile("log", "VENTA_CORDIAL", "Registro actualizado con error sid : " + sid);
                        continue;
                    }

                    WriteToFile("log", "VENTA_CORDIAL", "Llamando servicio " + strURLServicioEnviaVentaCordial);
                    WriteToFile("log", "VENTA_CORDIAL", "json por enviar " + resultado_proc);

                    // 2) Llamar al servicio REST
                    var client = new RestClient(strURLServicioEnviaVentaCordial);
                    var request = new RestRequest(Method.POST);

                    string auth = Convert.ToBase64String(
                        Encoding.ASCII.GetBytes($"{strUserServicioEnviaVentaCordial}:{strPasswordServicioEnviaVentaCordial}")
                    );

                    request.AddHeader("Accept", "application/json");
                    request.AddHeader("Content-Type", "application/json");
                    request.AddHeader("Authorization", "Basic " + auth);
                    request.AddParameter("application/json", resultado_proc, ParameterType.RequestBody);

                    IRestResponse response = client.Execute(request);

                    WriteToFile("log", "VENTA_CORDIAL", "Respuesta servicio: Status " + response.StatusCode
                        + " | Código :  " + (int)response.StatusCode
                        + " | Contenido " + response.Content);

                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        respuesta = response.Content;
                        string estado_actualizar = "ERROR";

                        WriteToFile("log", "VENTA_CORDIAL", "Procesando respuesta ");

                        try
                        {
                            using (JsonDocument doc = JsonDocument.Parse(respuesta))
                            {
                                if (doc.RootElement.TryGetProperty("success", out JsonElement successProp))
                                {
                                    estado_actualizar = successProp.GetBoolean() ? "FINALIZADO" : "ERROR";
                                }
                            }
                        }
                        catch (Exception exJson)
                        {
                            WriteToFile("log", "VENTA_CORDIAL", "Error parseando JSON: " + exJson.Message);
                            estado_actualizar = "ERROR";
                        }

                        conn2 = new OracleConnection();
                        conn2.ConnectionString = strCnnOra_rpt;
                        conn2.Open();

                        try
                        {
                            WriteToFile("log", "VENTA_CORDIAL", "ejecutando Update ");

                            string qryUpdate = "UPDATE REPORTUSER.TKPY_MENSAJE_CORDIAL " +
                                               "SET JSON_ENVIO = :json, ESTADO = :estado, RESPUESTA = :respuesta, FECHA_MODIFICACION = SYSDATE " +
                                               "WHERE SID = :sid";

                            OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);
                            cmdUpdate.Parameters.Add(":json", OracleDbType.Clob).Value = resultado_proc;
                            cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado_actualizar;
                            cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Varchar2).Value = respuesta;
                            cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                            cmdUpdate.ExecuteNonQuery();

                            WriteToFile("log", "VENTA_CORDIAL", "Update ejecutado exitosamente ");
                        }
                        catch (Exception ex2)
                        {
                            WriteToFile("log", "VENTA_CORDIAL", "Excepción: \r\n" + ex2.ToString());
                        }
                        finally
                        {
                            conn2.Close();
                            conn2.Dispose();
                        }
                    }
                }

                WriteToFile("log", "VENTA_CORDIAL", "Fin envio Ventas cordial");
                WriteToFile("log", "VENTA_CORDIAL", "*********************************************");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);
            }
            finally
            {
                connPrincipal?.Close();
                connPrincipal?.Dispose();
                tProcesaDocumento.Start();
            }
        }

        private string ObtenerJsonContacto(string docSid)
        {
            OracleConnection conn = null;
            string jsonRespuesta = "";

            try
            {
                WriteToFile("log", "ObtenerJsonContacto",
                $"Inicio generación JSON contacto | DOC_SID={docSid}");

                //---------------------------------------
                //CONEXION ORACLE
                //---------------------------------------
                WriteToFile("log", "ObtenerJsonContacto",
                "Abriendo conexión Oracle");

                conn = new OracleConnection(strCnnOra_rpt);
                conn.Open();

                WriteToFile("log", "ObtenerJsonContacto",
                "Conexión Oracle abierta correctamente");

                //---------------------------------------
                //VERIFICAR SI EL SID EXISTE
                //---------------------------------------

                WriteToFile("log", "ObtenerJsonContacto",
                $"Verificando existencia del SID en TKPY_INSERTA_JSON_CORDIAL | SID={docSid}");

                string sqlExiste =
                @"SELECT COUNT(1)
          FROM REPORTUSER.TKPY_INSERTA_JSON_CORDIAL
          WHERE SID = :sid";

                OracleCommand cmdExiste = new OracleCommand(sqlExiste, conn);
                cmdExiste.Parameters.Add(":sid", OracleDbType.Varchar2).Value = docSid;

                int existe = Convert.ToInt32(cmdExiste.ExecuteScalar());

                if (existe == 0)
                {
                    WriteToFile("log", "ObtenerJsonContacto",
                    $"SID NO EXISTE EN TABLA | SID={docSid} | PROCESO CANCELADO");

                    return "";
                }

                WriteToFile("log", "ObtenerJsonContacto",
                $"SID EXISTE | SID={docSid} | CONTINÚA PROCESO");

                //---------------------------------------
                //PREPARAR PROCEDIMIENTO
                //---------------------------------------

                WriteToFile("log", "ObtenerJsonContacto",
                "Preparando ejecución PROC_ARMA_JSON_CONTACTO");

                OracleCommand cmd = new OracleCommand(
                    "REPORTUSER.PROC_ARMA_JSON_CONTACTO",
                    conn);

                cmd.CommandType = CommandType.StoredProcedure;

                //---------------------------------------
                // PARAMETROS
                //---------------------------------------

                cmd.Parameters.Add(
                    "P_DOC_SID",
                    OracleDbType.Varchar2
                ).Value = docSid;

                cmd.Parameters.Add(
                    "P_RESPUESTA",
                    OracleDbType.Clob
                ).Direction = ParameterDirection.Output;

                //---------------------------------------
                // 4️⃣ EJECUTAR
                //---------------------------------------

                WriteToFile("log", "ObtenerJsonContacto",
                "Ejecutando procedimiento Oracle");

                cmd.ExecuteNonQuery();

                //---------------------------------------
                // 5️⃣ LEER RESPUESTA
                //---------------------------------------

                OracleClob clob =
                (OracleClob)cmd.Parameters["P_RESPUESTA"].Value;

                if (clob != null && !clob.IsNull)
                {
                    jsonRespuesta = clob.Value;
                }

                WriteToFile("log", "ObtenerJsonContacto",
                $"JSON generado correctamente | LENGTH={jsonRespuesta.Length}");

                WriteToFile("log", "ObtenerJsonContacto",
                $"JSON: {jsonRespuesta}");

                return jsonRespuesta;
            }
            catch (Exception ex)
            {
                WriteToFile("log", "ObtenerJsonContacto",
                $"ERROR ejecutando PROC_ARMA_JSON_CONTACTO: {ex}");

                return "";
            }
            finally
            {
                conn?.Close();
                conn?.Dispose();

                WriteToFile("log", "ObtenerJsonContacto",
                "Conexión Oracle cerrada");
            }
        }

        //Proceso de Shopping Uruguay
        private void EnviaTramaShopiUY(object sender, ElapsedEventArgs args)
        {
            OracleConnection connPrincipal = null;
            OracleConnection conn2 = null;
            string strSql = String.Empty;
            string estado;
            int statusCode;
            string statusDesc;

            tEnviaTramaShopiUY.Stop();

            try
            {
                WriteToFile("log", "EnviaTramaShopiUY", "*********************************************");
                WriteToFile("log", "EnviaTramaShopiUY", "Inicio Proceso integracion ventas Shopping Uruguay");

                connPrincipal = new OracleConnection(strCnnOra_rpt);
                connPrincipal.Open();

                using (var cmdSp = new OracleCommand("REPORTUSER.TKPY_GENERA_TRAMA_SHOPI", connPrincipal))
                {
                    cmdSp.CommandType = CommandType.StoredProcedure;
                    cmdSp.BindByName = true;
                    cmdSp.CommandTimeout = 180;

                    var pRespuesta = new OracleParameter("P_RESPUESTA", OracleDbType.Clob, ParameterDirection.Output);
                    cmdSp.Parameters.Add(pRespuesta);
                    cmdSp.ExecuteNonQuery();

                    string respuestaSP = "";
                    if (pRespuesta.Value != null && pRespuesta.Value is OracleClob clob && !clob.IsNull)
                        respuestaSP = clob.Value;

                    WriteToFile("log", "EnviaTramaShopiUY", "Respuesta SP: " + respuestaSP);

                    if (respuestaSP.Contains("ERROR||"))
                    {
                        WriteToFile("log", "EnviaTramaShopiUY", "El SP retorno error, se detiene el proceso");
                        return;
                    }
                }

                strSql = "SELECT SID,TRAMA_ENVIO " +
                         "FROM REPORTUSER.TKPY_ENVIA_VENTA_SHOPI " +
                         "WHERE ESTADO IN ('PENDIENTE', 'ERROR') " +
                         "AND NVL(INTENTOS, 0) < NVL(LIMITE_INTENTOS, 10) " +
                         "AND ROWNUM <= :max " +
                         "order by id_transaccion asc ";

                var oDtDoc = new DataTable();
                using (var da = new OracleDataAdapter(strSql, connPrincipal))
                {
                    da.SelectCommand.Parameters.Add(":max", OracleDbType.Int32).Value = int.Parse(strCantidadRegistrosEnviaTramaShopiUY);
                    WriteToFile("log", "EnviaTramaShopiUY", strSql);
                    da.Fill(oDtDoc);
                }

                if (oDtDoc.Rows.Count == 0)
                {
                    WriteToFile("log", "EnviaTramaShopiUY", "No existen tramas pendientes para enviar");
                    WriteToFile("log", "EnviaTramaShopiUY", "*********************************************");
                    return;
                }

                foreach (DataRow oDrDoc in oDtDoc.Rows)
                {
                    string sid = oDrDoc["SID"].ToString();
                    string tramaEnvio = oDrDoc["TRAMA_ENVIO"] is OracleClob clobTrama && !clobTrama.IsNull
                                            ? clobTrama.Value
                                            : oDrDoc["TRAMA_ENVIO"].ToString();

                    string respuesta = string.Empty;
                    string codigoRespuesta = string.Empty;

                    WriteToFile("log", "EnviaTramaShopiUY", "Llamando servicio SOAP: " + strURLServicioEnviaTramaShopiUY);
                    WriteToFile("log", "EnviaTramaShopiUY", "Trama enviada SID " + sid + ": " + tramaEnvio);

                    try
                    {
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(strURLServicioEnviaTramaShopiUY);

                        byte[] bytes = Encoding.UTF8.GetBytes(tramaEnvio);

                        request.Method = "POST";
                        request.ContentType = "text/xml;charset=utf-8";
                        request.ContentLength = bytes.Length;

                        // 🔐 AUTH BASIC
                        request.PreAuthenticate = true;
                        request.Credentials = new NetworkCredential(ShoppingUYUser, ShoppingUYPass);

                        // ⏱ Timeout
                        request.Timeout = 30000;

                        // ⚠️ SOAPAction (ajustar si el servicio lo requiere)
                        request.Headers.Add("SOAPAction", "\"\"");

                        // 📤 Envío
                        using (Stream stream = request.GetRequestStream())
                        {
                            stream.Write(bytes, 0, bytes.Length);
                        }

                        // 📥 Respuesta
                        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                        {
                            statusCode = (int)response.StatusCode;           // 200
                            statusDesc = response.StatusDescription;      // OK

                            WriteToFile("log", "EnviaTramaShopiUY", $"HTTP {statusCode} - {statusDesc}");

                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                respuesta = reader.ReadToEnd();
                            }
                        }

                        WriteToFile("log", "EnviaTramaShopiUY", "Respuesta servicio SID " + sid + ": " + respuesta);

                        if (!string.IsNullOrEmpty(respuesta))
                        {
                            WriteToFile("log", "EnviaTramaShopiUY", "Procesando respuesta");

                            try
                            {
                                XmlDocument xmlDoc = new XmlDocument();
                                xmlDoc.LoadXml(respuesta);

                                XmlNamespaceManager ns = new XmlNamespaceManager(xmlDoc.NameTable);
                                ns.AddNamespace("ns", "http://nodum.com.uy/soap/schemas/forms/v1.3/wsDeclaVtas");

                                string estadoResp = xmlDoc.SelectSingleNode("//ns:estado", ns)?.InnerText;
                                string mensajeResp = xmlDoc.SelectSingleNode("//ns:mensaje", ns)?.InnerText;
                                string identificador = xmlDoc.SelectSingleNode("//ns:identificador", ns)?.InnerText;


                                // 🔥 LÓGICA CORRECTA
                                if (estadoResp == "0")
                                {
                                    estado = "FINALIZADO";
                                    codigoRespuesta = "OK";
                                }
                                else
                                {
                                    estado = "ERROR";
                                    codigoRespuesta = $"{estadoResp} - {mensajeResp}";
                                }
                            }
                            catch (Exception exXml)
                            {
                                WriteToFile("log", "EnviaTramaShopiUY", "Error parseando XML: " + exXml.Message);
                                estado = "ERROR";
                                codigoRespuesta = "ERROR_PARSE";
                            }
                        }
                        else
                        {
                            estado = "ERROR";
                            codigoRespuesta = "SIN_RESPUESTA";
                        }


                    }
                    catch (WebException exHttp)
                    {
                        estado = "ERROR";
                        codigoRespuesta = "ERROR_HTTP";

                        if (exHttp.Response != null)
                        {
                            using (var errorResponse = (HttpWebResponse)exHttp.Response)
                            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                            {
                                respuesta = reader.ReadToEnd();

                                WriteToFile("log", "EnviaTramaShopiUY",
                                    $"HTTP ERROR {(int)errorResponse.StatusCode} - {errorResponse.StatusDescription}");

                                WriteToFile("log", "EnviaTramaShopiUY",
                                    "Detalle error: " + respuesta);
                            }
                        }
                        else
                        {
                            respuesta = exHttp.Message;
                            WriteToFile("log", "EnviaTramaShopiUY", "Error HTTP: " + exHttp.Message);
                        }
                    }

                    try
                    {
                        conn2 = new OracleConnection(strCnnOra_rpt);
                        conn2.Open();

                        string qryUpdate =
                            "UPDATE REPORTUSER.TKPY_ENVIA_VENTA_SHOPI " +
                            "SET ESTADO            = :estado, " +
                            "    RESPUESTA         = :respuesta, " +
                            "    CODIGO_RESPUESTA  = :codigo, " +
                            "    INTENTOS          = NVL(INTENTOS, 0) + 1, " +
                            "    FECHA_MODIFICACION = SYSDATE " +
                            "WHERE SID = :sid";

                        WriteToFile("log", "EnviaTramaShopiUY", "ejecutando Update ");

                        OracleCommand cmdUpdate = new OracleCommand(qryUpdate, conn2);
                        cmdUpdate.Parameters.Add(":estado", OracleDbType.Varchar2).Value = estado;
                        cmdUpdate.Parameters.Add(":respuesta", OracleDbType.Clob).Value = (object)respuesta ?? DBNull.Value;
                        cmdUpdate.Parameters.Add(":codigo", OracleDbType.Varchar2).Value = codigoRespuesta;
                        cmdUpdate.Parameters.Add(":sid", OracleDbType.Decimal).Value = sid;
                        cmdUpdate.ExecuteNonQuery();

                        WriteToFile("log", "EnviaTramaShopiUY", "Update ejecutado exitosamente ");
                    }
                    catch (Exception ex2)
                    {
                        WriteToFile("log", "EnviaTramaShopiUY", "Error actualizando tabla SID " + sid + ": " + ex2.ToString());
                    }
                    finally
                    {
                        conn2?.Close();
                        conn2?.Dispose();
                    }
                }

                WriteToFile("log", "EnviaTramaShopiUY", "Fin envio Tramas SOAP Uruguay");
                WriteToFile("log", "EnviaTramaShopiUY", "*********************************************");
            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepción EnviaTramaShopiUY: \r\n" + ex.ToString() + "\r\n" + ex.StackTrace);
            }
            finally
            {
                connPrincipal?.Close();
                connPrincipal?.Dispose();
                tEnviaTramaShopiUY.Start();
            }
        }



        #region " METODOS AUXILIARES"
        private string GeneraAutenticacion(string usuario, string password)
        {
            string authString = usuario + ":" + password;
            string authStringEnc = EncodeTo64(authString);
            string authorization = "Basic " + authStringEnc;

            return authorization;
        }

        private string RemoverCampoOk(string json)
        {
            try
            {
                var options = new JsonWriterOptions
                {
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                using (var doc = JsonDocument.Parse(json))
                using (var ms = new MemoryStream())
                using (var writer = new Utf8JsonWriter(ms, options))
                {
                    writer.WriteStartObject();

                    foreach (var prop in doc.RootElement.EnumerateObject())
                    {
                        if (prop.NameEquals("ok"))
                            continue;

                        writer.WritePropertyName(prop.Name);
                        prop.Value.WriteTo(writer);
                    }

                    writer.WriteEndObject();
                    writer.Flush();

                    return Encoding.UTF8.GetString(ms.ToArray());
                }
            }
            catch
            {
                return json;
            }
        }

        private string ObtenerFolioDesdeJson(string json)
        {
            try
            {
                var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("document", out JsonElement document))
                {
                    if (document.TryGetProperty("folio", out JsonElement folio))
                        return folio.GetString();
                }

                return "";
            }
            catch
            {
                return "";
            }
        }

        private (bool ok, string url, string respuesta) ObtenerUrlDocumentoSOAP(string rutEmpresa, int tipoDoc, string folio, string user, string pwd)
        {
            try
            {
                string soapUrl = "URL_DEL_SERVICIO_SOAP";

                string soapBody =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
            <soapenv:Header/>
            <soapenv:Body>
                <tem:getLinkPDF>
                    <tem:RutEmpresa>{rutEmpresa}</tem:RutEmpresa>
                    <tem:TipoDocto>{tipoDoc}</tem:TipoDocto>
                    <tem:FolioDocto>{folio}</tem:FolioDocto>
                    <tem:Usuario>{user}</tem:Usuario>
                    <tem:PWD>{pwd}</tem:PWD>
                </tem:getLinkPDF>
            </soapenv:Body>
        </soapenv:Envelope>";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(soapUrl);

                byte[] bytes = Encoding.UTF8.GetBytes(soapBody);

                request.Method = "POST";
                request.ContentType = "text/xml;charset=utf-8";
                request.ContentLength = bytes.Length;

                using (Stream stream = request.GetRequestStream())
                {
                    stream.Write(bytes, 0, bytes.Length);
                }

                using (WebResponse response = request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string soapResponse = reader.ReadToEnd();

                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(soapResponse);

                    string estatus = xmlDoc.GetElementsByTagName("Estatus")[0]?.InnerText;
                    string msg = xmlDoc.GetElementsByTagName("MsgEstatus")[0]?.InnerText;

                    if (estatus == "0")
                        return (true, msg, soapResponse);
                    else
                        return (false, "", soapResponse);
                }
            }
            catch (Exception ex)
            {
                return (false, "", ex.Message);
            }
        }

        private string SplitItemsPorTienda_Note8(string jsonOriginal, out string error)
        {
            error = "";

            try
            {
                using (var doc = JsonDocument.Parse(jsonOriginal))
                {
                    var root = doc.RootElement;

                    JsonElement itemsElem;
                    if (!root.TryGetProperty("items", out itemsElem) || itemsElem.ValueKind != JsonValueKind.Array)
                    {
                        // No hay items => no tocamos
                        return jsonOriginal;
                    }

                    using (var ms = new MemoryStream())
                    using (var writer = new Utf8JsonWriter(ms))
                    {
                        writer.WriteStartObject();

                        // Copiar todo menos "items"
                        foreach (var prop in root.EnumerateObject())
                        {
                            if (prop.NameEquals("items")) continue;

                            writer.WritePropertyName(prop.Name);
                            prop.Value.WriteTo(writer);
                        }

                        // Items nuevos
                        writer.WritePropertyName("items");
                        writer.WriteStartArray();

                        foreach (var itemElem in itemsElem.EnumerateArray())
                        {
                            if (itemElem.ValueKind != JsonValueKind.Object)
                                continue;

                            string note7 = GetStringProp(itemElem, "note7");

                            // 🔥 NUEVA REGLA: SOLO PASILLO
                            if (string.IsNullOrWhiteSpace(note7) ||
                                note7.Trim().ToLower() != "pasillo")
                            {
                                continue; // ❌ se descarta el item
                            }

                            string note8 = GetStringProp(itemElem, "note8");
                            int qtyOriginal = GetIntProp(itemElem, "quantity");

                            // note8 vacío => 1 item igual
                            if (string.IsNullOrWhiteSpace(note8))
                            {
                                WriteItemWithOverrides(writer, itemElem, qtyOriginal, null, note7, note8);
                                continue;
                            }

                            string parseErr;
                            var partes = ParseNote8(note8, out parseErr);

                            if (!string.IsNullOrWhiteSpace(parseErr))
                            {
                                error = parseErr;
                                return jsonOriginal;
                            }

                            if (partes.Count == 0)
                            {
                                WriteItemWithOverrides(writer, itemElem, qtyOriginal, null, note7, note8);
                                continue;
                            }

                            int sum = 0;
                            for (int i = 0; i < partes.Count; i++) sum += partes[i].Qty;

                            if (sum != qtyOriginal)
                            {
                                string sku = GetStringProp(itemElem, "sku");
                                error = "NOTE8 suma " + sum + " pero quantity=" + qtyOriginal +
                                        ". SKU=" + sku + ". NOTE8='" + note8 + "'";
                                return jsonOriginal;
                            }

                            for (int i = 0; i < partes.Count; i++)
                            {
                                WriteItemWithOverrides(writer, itemElem, partes[i].Qty, partes[i].StoreName, note7, note8);
                            }
                        }

                        writer.WriteEndArray();
                        writer.WriteEndObject();
                        writer.Flush();

                        return Encoding.UTF8.GetString(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                error = "Excepción split NOTE8: " + ex.Message;
                return jsonOriginal;
            }
        }

        private void WriteItemWithOverrides(
            Utf8JsonWriter writer,
            JsonElement originalItem,
            int newQty,
            string newStoreIdOrNull,
            string note7,
            string note8)
        {
            writer.WriteStartObject();

            bool wroteQuantity = false;
            bool wroteStoreId = false;
            bool wroteNote7 = false;
            bool wroteNote8 = false;

            foreach (var prop in originalItem.EnumerateObject())
            {
                if (prop.NameEquals("quantity"))
                {
                    writer.WriteNumber("quantity", newQty);
                    wroteQuantity = true;
                    continue;
                }

                if (prop.NameEquals("store_id"))
                {
                    // store_id, dejarlo tal cual viene
                    writer.WritePropertyName(prop.Name);
                    prop.Value.WriteTo(writer);
                    wroteStoreId = true;
                    continue;
                }

                if (prop.NameEquals("note7"))
                {
                    writer.WriteString("note7", note7 ?? "");
                    wroteNote7 = true;
                    continue;
                }

                if (prop.NameEquals("note8"))
                {
                    writer.WriteString("note8", note8 ?? "");
                    wroteNote8 = true;
                    continue;
                }

                writer.WritePropertyName(prop.Name);
                prop.Value.WriteTo(writer);
            }

            if (!wroteQuantity)
                writer.WriteNumber("quantity", newQty);



            // asegurar note7/note8 siempre presentes
            if (!wroteNote7)
                writer.WriteString("note7", note7 ?? "");

            if (!wroteNote8)
                writer.WriteString("note8", note8 ?? "");

            writer.WriteEndObject();
        }

        private string GetStringProp(JsonElement obj, string propName)
        {
            JsonElement v;
            if (!obj.TryGetProperty(propName, out v) ||
                v.ValueKind == JsonValueKind.Null ||
                v.ValueKind == JsonValueKind.Undefined)
                return "";

            if (v.ValueKind == JsonValueKind.String)
                return v.GetString() ?? "";

            return v.ToString();
        }

        private int GetIntProp(JsonElement obj, string propName)
        {
            JsonElement v;
            if (!obj.TryGetProperty(propName, out v) ||
                v.ValueKind == JsonValueKind.Null ||
                v.ValueKind == JsonValueKind.Undefined)
                return 0;

            if (v.ValueKind == JsonValueKind.Number)
            {
                int i;
                if (v.TryGetInt32(out i)) return i;

                long l;
                if (v.TryGetInt64(out l)) return (int)l;

                return 0;
            }

            if (v.ValueKind == JsonValueKind.String)
            {
                int i;
                if (int.TryParse(v.GetString(), out i)) return i;
            }

            return 0;
        }

        private sealed class Note8Part
        {
            public string StoreName;
            public int Qty;
        }

        private List<Note8Part> ParseNote8(string note8, out string error)
        {
            error = "";
            var result = new List<Note8Part>();

            string[] parts = note8.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                string p = (parts[i] ?? "").Trim();
                if (p.Length == 0) continue;

                int idx = p.LastIndexOf(':');
                if (idx <= 0 || idx == p.Length - 1)
                {
                    error = "NOTE8 inválido (sin ':qty'): '" + p + "' en NOTE8='" + note8 + "'";
                    return result;
                }

                string storeName = p.Substring(0, idx).Trim();
                string qtyTxt = p.Substring(idx + 1).Trim();

                if (storeName.Length == 0)
                {
                    error = "NOTE8 inválido (store vacío): '" + p + "'";
                    return result;
                }

                int qty;
                if (!int.TryParse(qtyTxt, out qty) || qty < 0)
                {
                    error = "NOTE8 inválido (qty no numérico): '" + p + "'";
                    return result;
                }

                // si tienda repetida, sumar
                bool found = false;
                for (int k = 0; k < result.Count; k++)
                {
                    if (string.Equals(result[k].StoreName, storeName, StringComparison.OrdinalIgnoreCase))
                    {
                        result[k].Qty += qty;
                        found = true;
                        break;
                    }
                }

                if (!found)
                    result.Add(new Note8Part { StoreName = storeName, Qty = qty });
            }

            return result;
        }



        private void LeerParametros()
        {
            try
            {
                WriteToFile("log", "servicio", "*****************************************************************");
                WriteToFile("log", "servicio", "Leyendo parametros de archivo " + IniFile);

                FicherosINI IniConf = new FicherosINI(AppDomain.CurrentDomain.BaseDirectory + "\\" + IniFile);

                //Parametros APIPAY
                strIntervaloEjecucionApiPay = IniConf.GetString("CONFIG_APIPAY", "IntervaloEjecucion", "60");
                strCantidadRegistrosApiPay = IniConf.GetString("CONFIG_APIPAY", "CantidadRegistros", "20");
                strURLServicioApiPay = IniConf.GetString("CONFIG_APIPAY", "URLServicio", "http://localhost:8000/payment");
                strURLServicioApiPay2 = IniConf.GetString("CONFIG_APIPAY", "URLServicio2", "http://localhost:8000/confirm");
                strURLServicioApiPay3 = IniConf.GetString("CONFIG_APIPAY", "URLServicio3", "http://localhost:8000/offlineConfirm");
                activoEnvioApiPay = IniConf.GetBoolean("CONFIG_APIPAY", "activoAPIPAY", false);
                strIntervaloSincronizaApiPayHQ = IniConf.GetString("CONFIG_APIPAY", "IntervaloEjecucion", "60");
                activoSincronizaApiPayHQ = IniConf.GetBoolean("CONFIG_APIPAY", "activoAPIPAYHQ", false);


                strServidorSMTP = IniConf.GetString("CORREO", "ServidorSMTP", "");
                strPuerto = IniConf.GetString("CORREO", "Puerto", "");
                boolSSL = IniConf.GetBoolean("CORREO", "SSL", false);
                strUsuario = IniConf.GetString("CORREO", "Usuario", "");
                strPassword = IniConf.GetString("CORREO", "Password", "");
                strFrom = IniConf.GetString("CORREO", "From", "");

                strIntervaloEjecucion = IniConf.GetString("CONFIG", "IntervaloEjecucion", "60");
                strCantidadRegistros = IniConf.GetString("CONFIG", "CantidadRegistros", "20");
                strURLServicio = IniConf.GetString("CONFIG", "URLServicio", "http://localhost:8089/TekappyWebApi/api/IntegracionIRSA");
                activoIRSA = IniConf.GetBoolean("CONFIG", "activoIRSA", false);


                strIntervaloEnviaVendedorIO = IniConf.GetString("VENDEDOR_IO", "strIntervaloEnviaVendedorIO", "60");
                strURLServicioEnviaVendedorIO = IniConf.GetString("VENDEDOR_IO", "strURLServicioEnviaVendedorIO", "");
                strCantidadRegistrosEnviaVendedorIO = IniConf.GetString("VENDEDOR_IO", "strCantidadRegistrosEnviaVendedorIO", "10");
                strURLServicioTokenEnviaVendedorIO = IniConf.GetString("VENDEDOR_IO", "strURLServicioTokenEnviaVendedorIO", "");
                activoEnviaVendedorIO = IniConf.GetBoolean("VENDEDOR_IO", "activoEnviaVendedorIO", false);


                strIntervaloEnviaStockReposicion = IniConf.GetString("REPO_STOCK", "strIntervaloEnviaStockReposicion", "60");
                strURLServicioEnviaStockReposicion = IniConf.GetString("REPO_STOCK", "strURLServicioEnviaStockReposicion", "");
                strCantidadRegistrosStockReposicion = IniConf.GetString("REPO_STOCK", "strCantidadRegistrosStockReposicion", "10");
                strURLServicioTokenStockReposicion = IniConf.GetString("REPO_STOCK", "strURLServicioTokenStockReposicion", "");
                activoEnviaStock = IniConf.GetBoolean("REPO_STOCK", "activoEnviaStock", false);


                strIntervaloEnviaVentaReposicion = IniConf.GetString("REPO_VENTA", "strIntervaloEnviaVentaReposicion", "60");
                strURLServicioEnviaVentaReposicion = IniConf.GetString("REPO_VENTA", "strURLServicioEnviaVentaReposicion", "");
                strCantidadRegistrosVentaReposicion = IniConf.GetString("REPO_VENTA", "strCantidadRegistrosVentaReposicion", "10");
                strURLServicioTokenVentaReposicion = IniConf.GetString("REPO_VENTA", "strURLServicioTokenVentaReposicion", "");
                activoEnviaVenta = IniConf.GetBoolean("REPO_VENTA", "activoEnviaVenta", false);


                strIntervaloEnviaVentaLevis = IniConf.GetString("NC_TCI", "strIntervaloEnviaVentaLevis", "60");
                strURLServicioEnviaVentaLevis = IniConf.GetString("NC_TCI", "strURLServicioEnviaVentaLevis", "");
                strCantidadRegistrosVentaLevis = IniConf.GetString("NC_TCI", "strCantidadRegistrosVentaLevis", "10");
                strURLServicioTokenVentaLevis = IniConf.GetString("NC_TCI", "strURLServicioTokenVentaLevis", "");
                activoEnviaLevis = IniConf.GetBoolean("NC_TCI", "activoEnviaLevis", false);



                strIntervaloEnviaStockCdReposicion = IniConf.GetString("STOCK_CD", "strIntervaloEnviaStockCdReposicion", "60");
                strURLServicioEnviaStockCDReposicion = IniConf.GetString("STOCK_CD", "strURLServicioEnviaStockCDReposicion", "");
                strCantidadRegistrosStocCDkReposicion = IniConf.GetString("STOCK_CD", "strCantidadRegistrosStocCDkReposicion", "10");
                strURLServicioTokenStockCDReposicion = IniConf.GetString("STOCK_CD", "strURLServicioTokenStockCDReposicion", "");
                activoEnviaStockCD = IniConf.GetBoolean("STOCK_CD", "activoEnviaStockCD", false);

                strURLServicioSAPStock = IniConf.GetString("STOCK_CD", "strURLServicioSAPStock", "60");
                strURLServicioSAPApiKey = IniConf.GetString("STOCK_CD", "strURLServicioSAPApiKey", "");

                strIntervaloSincronizaTiendasCorrelativo = IniConf.GetString("SINCRONIZA_TIENDAS_CORRELATIVO", "strIntervaloSincronizaTiendasCorrelativo", "60");
                strURLServicioSincronizaTiendasCorrelativo = IniConf.GetString("SINCRONIZA_TIENDAS_CORRELATIVO", "strURLServicioSincronizaTiendasCorrelativo", "");
                activoSincronizaTiendasCorrelativo = IniConf.GetBoolean("SINCRONIZA_TIENDAS_CORRELATIVO", "activoSincronizaTiendasCorrelativo", false);
                strURLServicioTokeAuthRS = IniConf.GetString("SINCRONIZA_TIENDAS_CORRELATIVO", "strURLServicioTokeAuthRS", "");
                strURLServicioTokenSincronizaTiendasCorrelativo = IniConf.GetString("SINCRONIZA_TIENDAS_CORRELATIVO", "strURLServicioTokenSincronizaTiendasCorrelativo", "");

                strIntervaloActualizaCorrelativo = IniConf.GetString("ACTUALIZA_CORRELATIVO", "strIntervaloActualizaCorrelativo", "60");
                strURLServicioActualizaCorrelativo = IniConf.GetString("ACTUALIZA_CORRELATIVO", "strURLServicioActualizaCorrelativo", "");
                strCantidadRegistrosActualizaCorrelativo = IniConf.GetString("ACTUALIZA_CORRELATIVO", "strCantidadRegistrosActualizaCorrelativo", "10");
                activoEnviaActualizaCorrelativo = IniConf.GetBoolean("ACTUALIZA_CORRELATIVO", "activoActualizaCorrelativo", false);
                strURLServicioTokeAuthRS = IniConf.GetString("ACTUALIZA_CORRELATIVO", "strURLServicioTokeAuthRS", "");
                strURLServicioTokenActualizaCorrelativo = IniConf.GetString("ACTUALIZA_CORRELATIVO", "strURLServicioTokenActualizaCorrelativo", "");

                strIntervaloSincronizaTiendasCorrelativoPRISM = IniConf.GetString("SINCRONIZA_CORRELATIVO_PRISM", "strIntervaloSincronizaTiendasCorrelativoPRISM", "60");
                activoSincronizaTiendasCorrelativoPRISM = IniConf.GetBoolean("SINCRONIZA_CORRELATIVO_PRISM", "activoSincronizaTiendasCorrelativoPRISM", false);
                strStoreNoTienda = IniConf.GetString("SINCRONIZA_CORRELATIVO_PRISM", "storeNoTienda", ""); //storeNoTienda
                strIpPrismDB = IniConf.GetString("SINCRONIZA_CORRELATIVO_PRISM", "IpPrismDB", "");

                // ACTUALIZA_CORRELATIVO_PRISM_CO
                strIntervaloActualizaCorrelativoPrismColombia = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM_CO", "strIntervaloActualizaCorrelativoPrismColombia", "60");
                activoActualizaCorrelativoPrismColombia = IniConf.GetBoolean("ACTUALIZA_CORRELATIVO_PRISM_CO", "activoActualizaCorrelativoPrismColombia", false);
                strCantidadTiendasActualizaColombia = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM_CO", "CantidadTiendasActualizaColombia", "10");
                strIpPrismDBActualizaColombia = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM_CO", "IpPrismDBActualizaColombia", "");
                strSbsNoActualizaColombia = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM_CO", "SbsNoActualizaColombia", "");

                // SINCRONIZA_CORRELATIVO_PRISM_CO
                strIntervaloSincronizaTiendasCorrelativoPrismColombia = IniConf.GetString("SINCRONIZA_CORRELATIVO_PRISM_CO", "strIntervaloSincronizaTiendasCorrelativoPrismColombia", "60");
                activoSincronizaTiendasCorrelativoPrismColombia = IniConf.GetBoolean("SINCRONIZA_CORRELATIVO_PRISM_CO", "activoSincronizaTiendasCorrelativoPrismColombia", false);
                strSbsNoColombia = IniConf.GetString("SINCRONIZA_CORRELATIVOS_CO", "SbsNoColombia", "4");
                strCantidadTiendasColombia = IniConf.GetString("SINCRONIZA_CORRELATIVOS_CO", "CantidadTiendasColombia", "50");
                strIpPrismDBColombia = IniConf.GetString("SINCRONIZA_CORRELATIVOS_CO", "IpPrismDBColombia", "");
                //servicio ENTREGA JSON EP-03
                strIntervaloEnviaJsonVentaOms = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "strIntervaloEnviaJsonVentaOms", "60");
                activoEnviaJsonVentaOms = IniConf.GetBoolean("ENVIA_JSON_VENTA_OMS", "activoEnviaJsonVentaOms", false);
                strUrlServicioVentaPOS = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "urlServicioVentaPOS", "");
                strTokenServicioVentaPOS = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "tokenServicioVentaPOS", "");
                strUrlSoapDTE = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "urlSoapDTE", "");
                strRutEmpresaDTE = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "rutEmpresaDTE", "");
                strTipoDocDTE = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "tipoDocDTE", "39");
                strUserDTE = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "userDTE", "");
                strPwdDTE = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "pwdDTE", "");
                strLimiteIntentosEnvio = IniConf.GetString("ENVIA_JSON_VENTA_OMS", "limiteIntentosEnvio", "10");

                // CUPON FUNCIONARIOS
                strIntervaloCuponFuncionarios = IniConf.GetString("CUPON_FUNCIONARIOS", "strIntervaloCuponFuncionarios", "60");
                strCantidadRegistrosCuponFuncionarios = IniConf.GetString("CUPON_FUNCIONARIOS", "strCantidadRegistrosCuponFuncionarios", "10");
                activoCuponFuncionarios = IniConf.GetBoolean("CUPON_FUNCIONARIOS", "activoCuponFuncionarios", false);

                strIntervaloActualizaCorrelativoPRISM = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM", "strIntervaloActualizaCorrelativoPRISM", "60");
                activoActualizaCorrelativoPRISM = IniConf.GetBoolean("ACTUALIZA_CORRELATIVO_PRISM", "activoActualizaCorrelativoPRISM", false);
                strStoreNoTiendaPrism = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM", "storeNoTiendaPrism", "");
                strIpPrismDataBase = IniConf.GetString("ACTUALIZA_CORRELATIVO_PRISM", "IpPrismDataBase", ""); ;

                // servicio ENVIA CONTACTO CORDIAL
                strIntervaloEnviaContactoCordial = IniConf.GetString("ENVIA_CONTACTO_CORDIAL", "strIntervaloEnviaContactoCordial", "60");
                activoEnviaContactoCordial = IniConf.GetBoolean("ENVIA_CONTACTO_CORDIAL", "activoEnviaContactoCordial", false);
                strURLServicioEnviaContactoCordial = IniConf.GetString("ENVIA_CONTACTO_CORDIAL", "strURLServicioEnviaContactoCordial", "");
                strPasswordServicioEnviaContactoCordial = IniConf.GetString("ENVIA_CONTACTO_CORDIAL", "strPasswordServicioEnviaContactoCordial", "");
                strUserServicioEnviaContactoCordial = IniConf.GetString("ENVIA_CONTACTO_CORDIAL", "strUserServicioEnviaContactoCordial", "");
                strCantidadRegistrosEnviaContactoCordial = IniConf.GetString("ENVIA_CONTACTO_CORDIAL", "strCantidadRegistrosEnviaContactoCordial", "50");


                // servicio ENVIA  Venta CORDIAL
                strIntervaloEnviaVentaCordial = IniConf.GetString("ENVIA_VENTA_CORDIAL", "strIntervaloEnviaVentaCordial", "60");
                activoEnviaVentaCordial = IniConf.GetBoolean("ENVIA_VENTA_CORDIAL", "activoEnviaVentaCordial", false);
                strURLServicioEnviaVentaCordial = IniConf.GetString("ENVIA_VENTA_CORDIAL", "strURLServicioEnviaVentaCordial", "");
                strUserServicioEnviaVentaCordial = IniConf.GetString("ENVIA_VENTA_CORDIAL", "strUserServicioEnviaVentaCordial", "");
                strPasswordServicioEnviaVentaCordial = IniConf.GetString("ENVIA_VENTA_CORDIAL", "strPasswordServicioEnviaVentaCordial", "");
                strCantidadRegistrosEnviaVentaCordial = IniConf.GetString("ENVIA_VENTA_CORDIAL", "strCantidadRegistrosEnviaVentaCordial", "50");
                // Integracion ENVIA TRAMA SOAP UY
                strIntervaloEnviaTramaShopiUY = IniConf.GetString("ENVIA_TRAMA_SOAP_UY", "strIntervaloEnviaTramaShopiUY", "60");
                activoEnviaTramaShopiUY = IniConf.GetBoolean("ENVIA_TRAMA_SOAP_UY", "activoEnviaTramaShopiUY", false);
                strURLServicioEnviaTramaShopiUY = IniConf.GetString("ENVIA_TRAMA_SOAP_UY", "strURLServicioEnviaTramaShopiUY", "");
                strCantidadRegistrosEnviaTramaShopiUY = IniConf.GetString("ENVIA_TRAMA_SOAP_UY", "strCantidadRegistrosEnviaTramaShopiUY", "10");
                ShoppingUYUser = IniConf.GetString("ENVIA_TRAMA_SOAP_UY", "ShoppingUYUser", "");
                ShoppingUYPass = IniConf.GetString("ENVIA_TRAMA_SOAP_UY", "ShoppingUYPass", "");

                //Actualizacion 
                strIntervaloEjecucionControlVersion = IniConf.GetString("CONTROL_SERVICIO", "strIntervaloEjecucionControlVersion", "60");
                activoControlVersion = IniConf.GetBoolean("CONTROL_SERVICIO", "activoControlVersion", false);

                //Configuracion general
                IpHq = IniConf.GetString("GENERAL", "IpHq", "");






                // Concatenación de parámetros
                string strParametros = "ServidorSMTP: " + strServidorSMTP + "\r\n"
                                             + "Puerto: " + strPuerto + "\r\n"
                                             + "SSL (bool): " + boolSSL.ToString() + "\r\n"
                                             + "Usuario: " + strUsuario + "\r\n"
                                             + "Password: " + strPassword + "\r\n"
                                             + "From: " + strFrom + "\r\n"
                                             + "IntervaloEjecucion: " + strIntervaloEjecucion + "\r\n"
                                             + "activoIRSA: " + activoIRSA + "\r\n"
                                             + "CantidadRegistros: " + strCantidadRegistros + "\r\n"
                                             + "URLServicio: " + strURLServicio + "\r\n"

                                             // VENDEDOR_IO
                                             + "IntervaloEnviaVendedorIO: " + strIntervaloEnviaVendedorIO + "\r\n"
                                             + "URLServicioEnviaVendedorIO: " + strURLServicioEnviaVendedorIO + "\r\n"
                                             + "CantidadRegistrosEnviaVendedorIO: " + strCantidadRegistrosEnviaVendedorIO + "\r\n"
                                             + "URLServicioTokenEnviaVendedorIO: " + strURLServicioTokenEnviaVendedorIO + "\r\n"
                                             + "activoEnviaVendedorIO: " + activoEnviaVendedorIO.ToString() + "\r\n"

                                             //Control versiones
                                             + "strIntervaloEjecucionControlVersion: " + strIntervaloEjecucionControlVersion + "\r\n"
                                             + "activoControlVersion: " + activoControlVersion.ToString() + "\r\n"
                                             + "IpHq: " + IpHq.ToString() + "\r\n"


                                             // REPO_STOCK
                                             + "IntervaloEnviaStockReposicion: " + strIntervaloEnviaStockReposicion + "\r\n"
                                             + "URLServicioEnviaStockReposicion: " + strURLServicioEnviaStockReposicion + "\r\n"
                                             + "CantidadRegistrosStockReposicion: " + strCantidadRegistrosStockReposicion + "\r\n"
                                             + "URLServicioTokenStockReposicion: " + strURLServicioTokenStockReposicion + "\r\n"
                                             + "activoEnviaStock: " + activoEnviaStock.ToString() + "\r\n"

                                             // REPO_VENTA
                                             + "IntervaloEnviaVentaReposicion: " + strIntervaloEnviaVentaReposicion + "\r\n"
                                             + "URLServicioEnviaVentaReposicion: " + strURLServicioEnviaVentaReposicion + "\r\n"
                                             + "CantidadRegistrosVentaReposicion: " + strCantidadRegistrosVentaReposicion + "\r\n"
                                             + "URLServicioTokenVentaReposicion: " + strURLServicioTokenVentaReposicion + "\r\n"
                                             + "activoEnviaVenta: " + activoEnviaVenta.ToString() + "\r\n"

                                             // LEVIS
                                             + "IntervaloEnviaVentaLevis: " + strIntervaloEnviaVentaLevis + "\r\n"
                                             + "URLServicioEnviaVentaLevis: " + strURLServicioEnviaVentaLevis + "\r\n"
                                             + "CantidadRegistrosVentaLevis: " + strCantidadRegistrosVentaLevis + "\r\n"
                                             + "URLServicioTokenVentaLevis: " + strURLServicioTokenVentaLevis + "\r\n"
                                             + "activoEnviaLevis: " + activoEnviaLevis.ToString() + "\r\n"

                                             // STOCK_CD 
                                             + "IntervaloEnviaStockCdReposicion: " + strIntervaloEnviaStockCdReposicion + "\r\n"
                                             + "URLServicioEnviaStockCDReposicion: " + strURLServicioEnviaStockCDReposicion + "\r\n"
                                             + "CantidadRegistrosStocCDkReposicion: " + strCantidadRegistrosStocCDkReposicion + "\r\n"
                                             + "URLServicioTokenStockCDReposicion: " + strURLServicioTokenStockCDReposicion + "\r\n"
                                             + "activoEnviaStockCD: " + activoEnviaStockCD + "\r\n"
                                             + "URLServicioSAPStock: " + strURLServicioSAPStock + "\r\n"
                                             + "URLServicioSAPApiKey: " + strURLServicioSAPApiKey + "\r\n"

                                             // ACTUALIZA_CORRELATIVO
                                             + "IntervaloActualizaCorrelativo: " + strIntervaloActualizaCorrelativo + "\r\n"
                                             + "URLServicioActualizaCorrelativo: " + strURLServicioActualizaCorrelativo + "\r\n"
                                             + "URLServicioTokeAuthRS: " + strURLServicioTokeAuthRS + "\r\n"
                                             + "CantidadRegistrosActualizaCorrelativo: " + strCantidadRegistrosActualizaCorrelativo + "\r\n"
                                             + "URLServicioTokenActualizaCorrelativo: " + strURLServicioTokenActualizaCorrelativo + "\r\n"
                                             + "activoActualizaCorrelativo: " + activoEnviaActualizaCorrelativo.ToString() + "\r\n"

                                             // SINCRONIZA_TIENDAS_CORRELATIVO
                                             + "IntervaloSincronizaTiendasCorrelativo: " + strIntervaloSincronizaTiendasCorrelativo + "\r\n"
                                             + "URLServicioSincronizaTiendasCorrelativo: " + strURLServicioSincronizaTiendasCorrelativo + "\r\n"
                                             + "URLServicioTokeAuthRS: " + strURLServicioTokeAuthRS + "\r\n"
                                             + "URLServicioTokenSincronizaTiendasCorrelativo: " + strURLServicioTokenSincronizaTiendasCorrelativo + "\r\n"
                                             + "activoSincronizaTiendasCorrelativo: " + activoSincronizaTiendasCorrelativo.ToString() + "\r\n"

                                             // SINCRONIZA_CORRELATIVO_PRISM_CO
                                             + "IntervaloSincronizaTiendasCorrelativoPrismColombia: " + strIntervaloSincronizaTiendasCorrelativoPrismColombia + "\r\n"
                                             + "activoSincronizaTiendasCorrelativoPrismColombia: " + activoSincronizaTiendasCorrelativoPrismColombia.ToString() + "\r\n"
                                             + "CantidadTiendasColombia: " + strCantidadTiendasColombia + "\r\n"
                                             + "SbsNoColombia: " + strSbsNoColombia + "\r\n"
                                             + "IpPrismDBColombia: " + strIpPrismDBColombia + "\r\n"

                                             // ENVIA_CONTACTO_CORDIAL
                                             + "IntervaloEnviaContactoCordial: " + strIntervaloEnviaContactoCordial + "\r\n"
                                             + "CantidadRegistrosEnviaContactoCordial: " + strCantidadRegistrosEnviaContactoCordial + "\r\n"
                                             + "URLServicioEnviaContactoCordial: " + strURLServicioEnviaContactoCordial + "\r\n"
                                             + "UserServicioEnviaContactoCordial: " + strUserServicioEnviaContactoCordial + "\r\n"
                                             + "PasswordServicioEnviaContactoCordial: " + strPasswordServicioEnviaContactoCordial + "\r\n"
                                             + "activoEnviaContactoCordial: " + activoEnviaContactoCordial.ToString() + "\r\n"

                                             // ENVIA_VENTA_CORDIAL
                                             + "strIntervaloEnviaVentaCordial: " + strIntervaloEnviaVentaCordial + "\r\n"
                                             + "strCantidadRegistrosEnviaVentaCordial: " + strCantidadRegistrosEnviaVentaCordial + "\r\n"
                                             + "strURLServicioEnviaVentaCordial: " + strURLServicioEnviaVentaCordial + "\r\n"
                                             + "strUserServicioEnviaVentaCordial: " + strUserServicioEnviaVentaCordial + "\r\n"
                                             + "strPasswordServicioEnviaVentaCordial: " + strPasswordServicioEnviaVentaCordial + "\r\n"
                                             + "activoEnviaVentaCordial: " + activoEnviaVentaCordial.ToString() + "\r\n"

                                             // SINCRONIZA_TIENDAS_CORRELATIVO_PRISM
                                             + "IntervaloSincronizaTiendasCorrelativoPRISM: " + strIntervaloSincronizaTiendasCorrelativoPRISM + "\r\n"
                                             + "activoSincronizaTiendasCorrelativoPRISM: " + activoSincronizaTiendasCorrelativoPRISM.ToString() + "\r\n"
                                             + "ipPrismDB: " + strIpPrismDB + "\r\n"
                                             + "storeNoTienda: " + strStoreNoTienda + "\r\n"

                                             //servicio ENTREGA JSON EP-03
                                             + "IntervaloEnviaJsonVentaOms: " + strIntervaloEnviaJsonVentaOms + "\r\n"
                                             + "activoEnviaJsonVentaOms: " + activoEnviaJsonVentaOms.ToString() + "\r\n"
                                             + "urlServicioVentaPOS: " + strUrlServicioVentaPOS + "\r\n"
                                             + "tokenServicioVentaPOS: " + strTokenServicioVentaPOS + "\r\n"
                                             + "urlSoapDTE: " + strUrlSoapDTE + "\r\n"
                                             + "rutEmpresaDTE: " + strRutEmpresaDTE + "\r\n"
                                             + "tipoDocDTE: " + strTipoDocDTE + "\r\n"
                                             + "userDTE: " + strUserDTE + "\r\n"
                                             + "pwdDTE: " + strPwdDTE + "\r\n"
                                             + "limiteIntentosEnvio: " + strLimiteIntentosEnvio + "\r\n"

                                             // ENVIA_TRAMA_SOAP_UY
                                             + "IntervaloEnviaTramaShopiUY: " + strIntervaloEnviaTramaShopiUY + "\r\n"
                                             + "activoEnviaTramaShopiUY: " + activoEnviaTramaShopiUY.ToString() + "\r\n"
                                             + "URLServicioEnviaTramaShopiUY: " + strURLServicioEnviaTramaShopiUY + "\r\n"
                                             + "CantidadRegistrosEnviaTramaShopiUY: " + strCantidadRegistrosEnviaTramaShopiUY + "\r\n"
                                             + "ShoppingUYUser: " + ShoppingUYUser + "\r\n"
                                             + "ShoppingUYPass: " + ShoppingUYPass + "\r\n"
                // CUPON FUNCIONARIOS

                // ACTUALIZA_CORRELATIVO_PRISM (TIENDA)
                + "IntervaloActualizaCorrelativoPRISM: " + strIntervaloActualizaCorrelativoPRISM + "\r\n"
                                             + "activoActualizaCorrelativoPRISM: " + activoActualizaCorrelativoPRISM.ToString() + "\r\n"
                                             + "storeNoTienda: " + strStoreNoTiendaPrism + "\r\n"
                                             + "ipPrismDataBase: " + strIpPrismDataBase + "\r\n";



                WriteToFile("log", "servicio", "Se ha Inicializado la Aplicacion con los siguientes Parametros: \r\n" + strParametros);
                WriteToFile("log", "servicio", "*****************************************************************");

            }
            catch (Exception ex)
            {
                WriteToFile("log", "servicio", "Excepcion LeerParametros INI: \r\n" + ex.Message + "\r\n" + ex.InnerException.ToString());
            }
        }

        public void WriteToFile(string Carpeta, string archivo, string Message)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "\\" + Carpeta;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\" + Carpeta + "\\" + DateTime.Now.Date.ToShortDateString().Replace('/', '_') + "_" + archivo + ".txt";
            if (!File.Exists(filepath))
            {
                // Create a file to write to.   
                using (StreamWriter sw = File.CreateText(filepath))
                {
                    sw.WriteLine(DateTime.Now.ToString() + "  " + Message);
                }
            }
            else
            {
                using (StreamWriter sw = File.AppendText(filepath))
                {
                    sw.WriteLine(DateTime.Now.ToString() + "  " + Message);
                }
            }
        }

        public string ReadFile(string archivo)
        {
            string content;
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\" + archivo;
            if (!File.Exists(filepath))
            {
                content = "";
            }
            else
            {
                content = File.ReadAllText(filepath);
            }
            return content;
        }



        public bool SendEmail(string from, string to, string subject, string body)
        {
            try
            {
                var fromAddress = new MailAddress(from);
                var smtp = new SmtpClient
                {
                    Host = strServidorSMTP,
                    Port = Convert.ToInt32(strPuerto),
                    EnableSsl = boolSSL,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, strPassword)
                };

                // Crear el mensaje SIN destinatarios aún
                var message = new MailMessage();
                message.From = fromAddress;
                message.Subject = subject;
                message.Body = body;

                // Separar direcciones (puede venir separado por ';' o ',')
                var toAddresses = to.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var address in toAddresses)
                {
                    message.To.Add(address.Trim());
                }

                try
                {
                    smtp.Send(message);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error al enviar correo: " + e.Message);
                    WriteToFile("log", "servicio", e.Message);
                    return false;
                }
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error al enviar correo: " + e.Message);
                WriteToFile("log", "servicio", e.Message);
                return false;
            }
        }


        public class SAPStockResponse
        {
            public string alu { get; set; }
            public string cantidad { get; set; }
        }

        #endregion

        #region " METODOS UTILITARIOS"

        internal class FicherosINI
        {
            // Funciones del API de Windows para ficheros INI
            [System.Runtime.InteropServices.DllImport("kernel32.dll")]
            private static extern int GetPrivateProfileString(string lpApplicationName, string lpKeyName, string lpDefault, System.Text.StringBuilder lpReturnedString, int nSize, string lpFileName);

            [System.Runtime.InteropServices.DllImport("kernel32.dll")]
            private static extern int WritePrivateProfileString(string lpApplicationName, string lpKeyName, string lpString, string lpFileName);

            [System.Runtime.InteropServices.DllImport("kernel32.dll")]
            private static extern int GetPrivateProfileInt(string lpApplicationName, string lpKeyName, int nDefault, string lpFileName);

            [System.Runtime.InteropServices.DllImport("kernel32.dll")]
            private static extern int FlushPrivateProfileString(int lpApplicationName, int lpKeyName, int lpString, string lpFileName);

            private string strFilename;

            // Constructor, para aceptar el fichero INI
            public FicherosINI(string Filename)
            {
                strFilename = Filename;
            }

            // Propiedad sólo lectura con nombre de fichero
            public string FileName
            {
                get
                {
                    return strFilename;
                }
            }

            // Función para leer cadena de texto (string) de fichero INI
            public string GetString(string Section, string Key, string Default)
            {
                int intCharCount;
                System.Text.StringBuilder objResult = new System.Text.StringBuilder(256);

                intCharCount = GetPrivateProfileString(Section, Key, Default, objResult, objResult.Capacity, strFilename);
                if (intCharCount > 0)
                    return objResult.ToString().PadLeft(intCharCount);
                else
                    return "";
            }

            // Función para leer un valor numérico del fichero INI
            public int GetInteger(string Section, string Key, int Default)
            {
                return GetPrivateProfileInt(Section, Key, Default, strFilename);
            }

            // Función para leer un valor booleano de fichero INI
            public bool GetBoolean(string Section, string Key, bool Default)
            {
                return (GetPrivateProfileInt(Section, Key, System.Convert.ToInt32(Default), strFilename) == 1);
            }

            // Función para escribir valor de cadena (string) en fichero INI
            public void WriteString(string Section, string Key, string Value)
            {
                WritePrivateProfileString(Section, Key, Value, strFilename);
                Flush();
            }

            // Función para escribir valor numérico en fichero INI
            public void WriteInteger(string Section, string Key, int Value)
            {
                // Writes an integer to your INI file
                WriteString(Section, Key, System.Convert.ToString(Value));
                Flush();
            }

            // Función para escribir valor booleano en fichero INI
            public void WriteBoolean(string Section, string Key, bool Value)
            {
                // Writes a boolean to your INI file
                WriteString(Section, Key, System.Convert.ToString(Math.Abs(System.Convert.ToInt32(Value))));
                Flush();
            }

            // Guarda los cambios de la caché en fichero INI
            public void Flush()
            {

                FlushPrivateProfileString(0, 0, 0, strFilename);
            }
        }

        internal class Oracle : IDisposable
        {
            private OleDbTransaction oTransaccion;
            private OleDbConnection oConexion;
            private bool InTrans = false;
            private int gTimeOut;
            private OleDbDataAdapter DataAdapter = new OleDbDataAdapter();
            bool disposed = true;

            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }

            protected virtual void Dispose(bool disposing)
            {
                if (disposed)
                    return;

                if (disposing)
                {
                    // Free any other managed objects here.
                    oTransaccion.Dispose();
                    oConexion.Dispose();
                    DataAdapter.Dispose();
                    //
                }
                disposed = true;
            }

            public void BeginTransaction()
            {
                try
                {
                    oTransaccion = oConexion.BeginTransaction();
                    InTrans = true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public void Commit()
            {
                try
                {
                    if (InTrans)
                    {
                        oTransaccion.Commit();
                        InTrans = false;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public void Rollback()
            {
                try
                {
                    if (InTrans)
                    {
                        oTransaccion.Rollback();
                        InTrans = false;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public void ConnectionOpen(string StringConexion)
            {
                try
                {
                    oConexion = new OleDbConnection(StringConexion);
                    oConexion.Open();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public void ConnectionClose()
            {
                oConexion.Close();
                oConexion.Dispose();
            }

            public long Write(string sSql, ref double nFilasAfectadas)
            {
                OleDbCommand oComando = default(OleDbCommand);

                try
                {
                    oComando = new OleDbCommand(sSql, oConexion);
                    oComando.Transaction = oTransaccion;
                    oComando.CommandTimeout = gTimeOut;

                    nFilasAfectadas = oComando.ExecuteNonQuery();
                    oComando.Dispose();
                    return (long)Results.Ok;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public long Read(string sSql, ref DataSet oDataSet)
            {
                OleDbCommand oComando = default(OleDbCommand);
                OleDbDataAdapter oDataAD = default(OleDbDataAdapter);

                try
                {
                    oComando = new OleDbCommand(sSql, oConexion);
                    oComando.CommandTimeout = gTimeOut;

                    oDataAD = new OleDbDataAdapter(oComando);

                    oDataSet = new DataSet();
                    oDataAD.Fill(oDataSet);
                    oComando.Dispose();
                    oDataAD.Dispose();
                    return (long)Results.Ok;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public long Read(string sSql, ref DataTable oDataTable)
            {
                OleDbCommand oComando = default(OleDbCommand);
                OleDbDataAdapter oDataAD = default(OleDbDataAdapter);
                try
                {
                    oComando = new OleDbCommand(sSql, oConexion);
                    oComando.CommandTimeout = gTimeOut;

                    oDataAD = new OleDbDataAdapter(oComando);

                    oDataTable = new DataTable();
                    oDataAD.Fill(oDataTable);

                    oComando.Dispose();
                    oDataAD.Dispose();

                    return (long)Results.Ok;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public long Read(string sSql, ref OleDbDataReader oDataReader)
            {
                OleDbCommand oComando = default(OleDbCommand);

                try
                {
                    oComando = new OleDbCommand(sSql, oConexion);
                    oComando.CommandTimeout = gTimeOut;

                    if (InTrans)
                        oComando.Transaction = oTransaccion;
                    oDataReader = oComando.ExecuteReader();

                    oComando.Dispose();
                    return (int)Results.Ok;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            public Oracle(int QueryTimeOut)
            {
                gTimeOut = QueryTimeOut;
            }

            enum Results
            {
                Empty = 0,
                Ok = 1,
                Err = 2
            }
        }

        static public string EncodeTo64(string toEncode)

        {
            byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(toEncode);
            string returnValue = System.Convert.ToBase64String(toEncodeAsBytes);
            return returnValue;

        }

        public class EndpointResponseApiPay
        {
            public string intent { get; set; }
            public string commerce { get; set; }
            public int code { get; set; }
            public string message { get; set; }
            public object posTransactionDetail { get; set; }
        }

        public sealed class EndpointResponse

        {

            [JsonPropertyName("success")]
            public bool success { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; } = "";

            [JsonPropertyName("code")]
            public int Code { get; set; }

            [JsonPropertyName("caea")]
            public string caea { get; set; }

            [JsonPropertyName("cae")]
            public string cae { get; set; }

            /*
            [JsonPropertyName("folio")]
            public int folio { get; set; }
            */

            [JsonPropertyName("folio")]
            public string folio { get; set; }

            [JsonPropertyName("serie")]
            public string serie { get; set; }
        }


        public class PrismResponse
        {
            public List<PrismData> Data { get; set; }
        }

        public class PrismData
        {
            public bool Success { get; set; }
            public string Sid { get; set; }
            public int Rowversion { get; set; }
            public string Idexterno { get; set; }
            public int Fiscaldocno { get; set; }
            public string Trackingno { get; set; }
            public string ErrorMsg { get; set; }
        }

        #endregion

    }
}

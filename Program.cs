using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using VocesDelCorazonPlayer.UI.Forms;

namespace VocesDelCorazonPlayer
{
    internal static class Program
    {
        // =====================================================
        // 🔒 INSTANCIA ÚNICA ULTRA ENGINE
        // =====================================================

        private static Mutex? instanciaMutex;

        // =====================================================
        // 🚀 VARIABLES DEL MOTOR
        // =====================================================

        private static readonly Stopwatch _motorTiempo =
            Stopwatch.StartNew();

        private static bool _modoUltraActivo = true;

        private static long _ramInicial = 0;

        private static readonly object _lockerSistema =
            new object();

        // =====================================================
        // 🚀 API WINDOWS NATIVA
        // =====================================================

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(
            IntPtr process,
            int minimumWorkingSetSize,
            int maximumWorkingSetSize
        );

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("kernel32.dll")]
        private static extern bool SetPriorityClass(
            IntPtr hProcess,
            uint dwPriorityClass
        );

        [DllImport("kernel32.dll")]
        private static extern bool SetThreadPriority(
            IntPtr hThread,
            int nPriority
        );

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentThread();

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("psapi.dll")]
        private static extern bool EmptyWorkingSet(
            IntPtr hwProc
        );

        [DllImport("kernel32.dll")]
        private static extern bool SetProcessInformation(
            IntPtr hProcess,
            int ProcessInformationClass,
            ref PROCESS_POWER_THROTTLING_STATE lpBuffer,
            uint dwLength
        );

        // =====================================================
        // ⚡ PRIORIDADES NATIVAS
        // =====================================================

        private const uint HIGH_PRIORITY_CLASS = 0x00000080;

        private const int THREAD_PRIORITY_TIME_CRITICAL = 15;

        // =====================================================
        // ⚡ POWER THROTTLING
        // =====================================================

        private const int ProcessPowerThrottling = 4;

        private const uint PROCESS_POWER_THROTTLING_CURRENT_VERSION = 1;

        private const uint PROCESS_POWER_THROTTLING_EXECUTION_SPEED = 0x1;

        [StructLayout(LayoutKind.Sequential)]
        private struct PROCESS_POWER_THROTTLING_STATE
        {
            public uint Version;
            public uint ControlMask;
            public uint StateMask;
        }

        // =====================================================
        // 🎯 MAIN ULTRA HD
        // =====================================================

        [STAThread]
        private static void Main()
        {
            bool nuevaInstancia = false;

            try
            {
                // =================================================
                // 🔒 INSTANCIA ÚNICA
                // =================================================

                instanciaMutex = new Mutex(
                    true,
                    "VOCES_DEL_CORAZON_PLAYER_ULTRA_ENGINE_X",
                    out nuevaInstancia
                );

                if (!nuevaInstancia)
                {
                    MessageBox.Show(
                        "El reproductor ya está abierto.",
                        "Motor Detectado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                // =================================================
                // ⚡ TIEMPO DE ARRANQUE
                // =================================================

                _ramInicial =
                    GC.GetTotalMemory(false);

                // =================================================
                // 🚀 OPTIMIZACIONES
                // =================================================

                ActivarModoUltra();

                OptimizarCPU();

                OptimizarHilos();

                ConfigurarGC();

                ConfigurarDPI();

                ConfigurarTimers();

                DesactivarPowerThrottling();

                ConfigurarErroresGlobales();

                OptimizarThreadPool();

                PrecargarJIT();

                PrecargarDLLs();

                CalentarMotorInterno();

                OptimizarMemoria();

                // =================================================
                // 🎨 WINFORMS
                // =================================================

                Application.EnableVisualStyles();

                Application.SetCompatibleTextRenderingDefault(false);

                try
                {
                    ApplicationConfiguration.Initialize();
                }
                catch
                {
                }

                // =================================================
                // 🚀 EJECUTAR
                // =================================================

                using (MainForm form = new MainForm())
                {
                    Application.Run(form);
                }
            }
            catch (Exception ex)
            {
                MostrarErrorCritico(ex);
            }
            finally
            {
                FinalizarMotor();
            }
        }

        // =====================================================
        // 🚀 MODO ULTRA
        // =====================================================

        private static void ActivarModoUltra()
        {
            try
            {
                Process proceso =
                    Process.GetCurrentProcess();

                proceso.PriorityClass =
                    ProcessPriorityClass.RealTime;

                Thread.CurrentThread.Priority =
                    ThreadPriority.Highest;

                SetPriorityClass(
                    proceso.Handle,
                    HIGH_PRIORITY_CLASS
                );

                SetThreadPriority(
                    GetCurrentThread(),
                    THREAD_PRIORITY_TIME_CRITICAL
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 CPU EXTREMA
        // =====================================================

        private static void OptimizarCPU()
        {
            try
            {
                Process proceso =
                    Process.GetCurrentProcess();

                try
                {
                    long mascara = 0;

                    for (int i = 0;
                         i < Environment.ProcessorCount;
                         i++)
                    {
                        mascara |= (1L << i);
                    }

                    proceso.ProcessorAffinity =
                        (IntPtr)mascara;
                }
                catch
                {
                }

                // =============================================
                // PRIORIDAD IO
                // =============================================

                proceso.PriorityBoostEnabled = true;
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 HILOS
        // =====================================================

        private static void OptimizarHilos()
        {
            try
            {
                ThreadPool.SetMinThreads(
                    Environment.ProcessorCount * 8,
                    Environment.ProcessorCount * 8
                );

                ThreadPool.SetMaxThreads(
                    Environment.ProcessorCount * 32,
                    Environment.ProcessorCount * 32
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 GARBAGE COLLECTOR
        // =====================================================

        private static void ConfigurarGC()
        {
            try
            {
                GCSettings.LatencyMode =
                    GCLatencyMode.SustainedLowLatency;

                GCSettings.LargeObjectHeapCompactionMode =
                    GCLargeObjectHeapCompactionMode.CompactOnce;

                RuntimeHelpers.PrepareConstrainedRegions();

                GC.Collect(
                    GC.MaxGeneration,
                    GCCollectionMode.Forced,
                    true,
                    true
                );

                GC.WaitForPendingFinalizers();

                GC.Collect(
                    GC.MaxGeneration,
                    GCCollectionMode.Forced,
                    true,
                    true
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 DPI
        // =====================================================

        private static void ConfigurarDPI()
        {
            try
            {
                SetProcessDPIAware();

                Application.SetHighDpiMode(
                    HighDpiMode.PerMonitorV2
                );
            }
            catch
            {
                try
                {
                    Application.SetHighDpiMode(
                        HighDpiMode.SystemAware
                    );
                }
                catch
                {
                }
            }
        }

        // =====================================================
        // 🚀 TIMERS
        // =====================================================

        private static void ConfigurarTimers()
        {
            try
            {
                TimeBeginPeriod(1);
            }
            catch
            {
            }
        }

        [DllImport("winmm.dll")]
        private static extern uint TimeBeginPeriod(
            uint uMilliseconds
        );

        [DllImport("winmm.dll")]
        private static extern uint TimeEndPeriod(
            uint uMilliseconds
        );

        // =====================================================
        // 🚀 POWER THROTTLING OFF
        // =====================================================

        private static void DesactivarPowerThrottling()
        {
            try
            {
                PROCESS_POWER_THROTTLING_STATE state =
                    new PROCESS_POWER_THROTTLING_STATE
                    {
                        Version =
                            PROCESS_POWER_THROTTLING_CURRENT_VERSION,

                        ControlMask =
                            PROCESS_POWER_THROTTLING_EXECUTION_SPEED,

                        StateMask = 0
                    };

                SetProcessInformation(
                    GetCurrentProcess(),
                    ProcessPowerThrottling,
                    ref state,
                    (uint)Marshal.SizeOf<
                        PROCESS_POWER_THROTTLING_STATE>()
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 ERRORES GLOBALES
        // =====================================================

        private static void ConfigurarErroresGlobales()
        {
            try
            {
                Application.ThreadException +=
                    Application_ThreadException;

                AppDomain.CurrentDomain.UnhandledException +=
                    CurrentDomain_UnhandledException;

                TaskScheduler.UnobservedTaskException +=
                    TaskScheduler_UnobservedTaskException;
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 THREADPOOL
        // =====================================================

        private static void OptimizarThreadPool()
        {
            try
            {
                ThreadPool.GetMinThreads(
                    out int worker,
                    out int io
                );

                if (worker < Environment.ProcessorCount * 8)
                {
                    ThreadPool.SetMinThreads(
                        Environment.ProcessorCount * 8,
                        Environment.ProcessorCount * 8
                    );
                }
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 PRECARGAR JIT
        // =====================================================

        private static void PrecargarJIT()
        {
            try
            {
                RuntimeHelpers.RunClassConstructor(
                    typeof(MainForm).TypeHandle
                );

                RuntimeHelpers.RunClassConstructor(
                    typeof(Form).TypeHandle
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 PRECARGAR DLLS
        // =====================================================

        private static void PrecargarDLLs()
        {
            try
            {
                Assembly.GetExecutingAssembly();

                typeof(string).Assembly.ToString();

                typeof(Form).Assembly.ToString();

                typeof(Task).Assembly.ToString();
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 CALENTAR MOTOR
        // =====================================================

        private static void CalentarMotorInterno()
        {
            try
            {
                Parallel.For(
                    0,
                    Environment.ProcessorCount,
                    i =>
                    {
                        try
                        {
                            Stopwatch.StartNew();

                            Thread.SpinWait(50000);
                        }
                        catch
                        {
                        }
                    }
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 MEMORIA
        // =====================================================

        private static void OptimizarMemoria()
        {
            try
            {
                LiberarRAM();

                EmptyWorkingSet(
                    Process.GetCurrentProcess().Handle
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🚀 LIBERAR RAM
        // =====================================================

        private static void LiberarRAM()
        {
            try
            {
                Process proceso =
                    Process.GetCurrentProcess();

                SetProcessWorkingSetSize(
                    proceso.Handle,
                    -1,
                    -1
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🛡️ ERROR UI
        // =====================================================

        private static void Application_ThreadException(
            object sender,
            ThreadExceptionEventArgs e
        )
        {
            MostrarErrorCritico(e.Exception);
        }

        // =====================================================
        // 🛡️ ERROR SISTEMA
        // =====================================================

        private static void CurrentDomain_UnhandledException(
            object sender,
            UnhandledExceptionEventArgs e
        )
        {
            try
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MostrarErrorCritico(ex);
                }
            }
            catch
            {
            }
        }

        // =====================================================
        // 🛡️ ERROR TASK
        // =====================================================

        private static void TaskScheduler_UnobservedTaskException(
            object? sender,
            UnobservedTaskExceptionEventArgs e
        )
        {
            try
            {
                e.SetObserved();

                MostrarErrorCritico(e.Exception);
            }
            catch
            {
            }
        }

        // =====================================================
        // ❌ ERROR CRÍTICO
        // =====================================================

        private static void MostrarErrorCritico(
            Exception ex
        )
        {
            try
            {
                string mensaje =
                    "Motor multimedia crítico.\n\n" +
                    "Mensaje:\n" +
                    ex.Message +
                    "\n\nTipo:\n" +
                    ex.GetType().Name;

                MessageBox.Show(
                    mensaje,
                    "Motor Ultra HD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch
            {
            }
        }

        // =====================================================
        // 🧹 FINALIZAR MOTOR
        // =====================================================

        private static void FinalizarMotor()
        {
            try
            {
                TimeEndPeriod(1);

                LiberarRAM();

                GCSettings.LatencyMode =
                    GCLatencyMode.Interactive;

                GC.Collect(
                    GC.MaxGeneration,
                    GCCollectionMode.Forced,
                    true,
                    true
                );

                GC.WaitForPendingFinalizers();

                GC.Collect(
                    GC.MaxGeneration,
                    GCCollectionMode.Forced,
                    true,
                    true
                );

                try
                {
                    instanciaMutex?.ReleaseMutex();
                }
                catch
                {
                }

                instanciaMutex?.Dispose();
            }
            catch
            {
            }
        }
    }
}
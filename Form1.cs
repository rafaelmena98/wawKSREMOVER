using System;
using System.Collections.Generic; // <--- Importante para usar List<>
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaWKSRemover
{
    public partial class Form1 : Form
    {
        private MemoryManager _memoryManager = new MemoryManager();

        // 1. CACHÉ DE DIRECCIONES (Ahora usan List para guardar múltiples instancias)
        private List<IntPtr> _addrRadar = new List<IntPtr>();
        private List<IntPtr> _addrArtillery = new List<IntPtr>();
        private List<IntPtr> _addrDogs = new List<IntPtr>();
        private List<IntPtr> _addrKillstreakN = new List<IntPtr>();

        // 2. ESTADOS DEL LOOP (ON/OFF)
        private bool _loopRadar = false;
        private bool _loopArtillery = false;
        private bool _loopDogs = false;
        private bool _loopKillstreakN = false;
        private bool _loopWarHud = false;

        // 3. WAR HUD BATCH STRINGS & ADDRESSES
        private readonly string[] _warHudStrings = new string[]
        {
            "MENU_WAR_STATUS_NEUTRAL_COOK", "MP_END_OF_REGULATION", "MP_MOMENTUM",
            "MP_MOMENTUM_DESC", "MP_MOMENTUM_LOST", "MP_MOMENTUM_LOST_DESC",
            "MP_BLITZKRIEG", "MP_BLITZKRIEG_DESC", "MP_CAPTURING_FLAG",
            "MP_ENEMY_FLAG_CAPTURED_BY", "MP_NEUTRAL_FLAG_CAPTURED_BY",
            "MP_FRIENDLY_FLAG_CAPTURED_BY", "MENU_WAR_STATUS_CONTESTED",
            "MENU_WAR_STATUS_TAKING", "MENU_WAR_STATUS_TAKEN", "MP_ONEFLAGWINS",
            "MP_FINALFIGHT", "MP_WAR_TEAM_RESPAWN_PENALTY",
            "MP_WAR_OTHERTEAM_RESPAWN_PENALTY", "MP_WAR_NO_RESPAWN_PENALTY",
            "MP_WAR_TEAMS_WERE_EVEN", "MP_WAR_TEAM_WAS_LEADING",
            "MP_WAR_OTHERTEAM_WAS_LEADING"
        };

        // Array de listas para cachear TODAS las direcciones de cada string
        private List<IntPtr>[] _warHudAddresses;

        public Form1()
        {
            InitializeComponent();

            // Inicializamos el array de listas con el mismo tamaño que los strings
            _warHudAddresses = new List<IntPtr>[_warHudStrings.Length];
            for (int i = 0; i < _warHudAddresses.Length; i++)
            {
                _warHudAddresses[i] = new List<IntPtr>();
            }
        }

        private void BtnAttach_Click(object sender, EventArgs e)
        {
            TxtLog.Text = "Connecting...";
            bool isAttached = _memoryManager.AttachToProcess("CoDWaWMP");

            if (isAttached)
            {
                BtnStatus.Text = "Connected";
                BtnStatus.ForeColor = Color.Green;
                TxtLog.Text = "Ready! Haz clic en los botones para activar el Auto-Remove.";

                // Limpiamos las listas de direcciones antiguas
                _addrRadar.Clear();
                _addrArtillery.Clear();
                _addrDogs.Clear();
                _addrKillstreakN.Clear();

                // Limpiamos la caché del array de War HUD
                for (int i = 0; i < _warHudAddresses.Length; i++)
                {
                    _warHudAddresses[i].Clear();
                }
            }
            else
            {
                BtnStatus.Text = "Game not found";
                BtnStatus.ForeColor = Color.Red;
                TxtLog.Text = "Open CoDWaWMP.exe first.";
            }
        }

        // --- BOTONES CON LOOPS ASÍNCRONOS (Toggles) ---

        // =========================================================================
        // BOTÓN: WAR HUD CLEAN UP
        // =========================================================================
        private async void BtnWarHudCleanup_Click(object sender, EventArgs e)
        {
            _loopWarHud = !_loopWarHud;

            if (_loopWarHud)
            {
                int foundCount = 0;
                int totalInstances = 0;

                for (int i = 0; i < _warHudStrings.Length; i++)
                {
                    // Si la lista está vacía, buscamos todas las instancias en memoria
                    if (_warHudAddresses[i].Count == 0)
                    {
                        _warHudAddresses[i] = _memoryManager.FindAllStringAddresses(_warHudStrings[i]);
                    }

                    if (_warHudAddresses[i].Count > 0)
                    {
                        foundCount++;
                        totalInstances += _warHudAddresses[i].Count;
                    }
                }

                if (foundCount > 0)
                {
                    BtnWarHudCleanup.BackColor = Color.LightGreen;
                    BtnWarHudCleanup.Text = "War HUD: ON";
                    UpdateLog(true, $"WAR HUD ({foundCount}/{_warHudStrings.Length} strings | {totalInstances} instancias totales)");

                    // Loop de inyección
                    while (_loopWarHud)
                    {
                        for (int i = 0; i < _warHudStrings.Length; i++)
                        {
                            // Iteramos sobre todas las direcciones (instancias) de este string
                            foreach (IntPtr addr in _warHudAddresses[i])
                            {
                                _memoryManager.ClearString(addr, _warHudStrings[i].Length);
                            }
                        }
                        await Task.Delay(16); // 16ms = ~60 FPS
                    }
                }
                else
                {
                    _loopWarHud = false;
                    UpdateLog(false, "WAR HUD STRINGS");
                }
            }
            else
            {
                BtnWarHudCleanup.BackColor = DefaultBackColor;
                BtnWarHudCleanup.Text = "WAR HUD CLEAN UP";
                UpdateLog(true, "WAR HUD CLEAN UP (Loop OFF)");
            }
        }

        // =========================================================================
        // BOTONES ORIGINALES
        // =========================================================================

        private async void BtnRemoveRadar_Click(object sender, EventArgs e)
        {
            _loopRadar = !_loopRadar;
            string targetString = "MP_EARNED_RADAR";

            if (_loopRadar)
            {
                if (_addrRadar.Count == 0)
                    _addrRadar = _memoryManager.FindAllStringAddresses(targetString);

                if (_addrRadar.Count > 0)
                {
                    BtnRemoveRadar.BackColor = Color.LightGreen;
                    BtnRemoveRadar.Text = "Radar: ON";
                    UpdateLog(true, $"{targetString} ({_addrRadar.Count} instancias encontradas)");

                    while (_loopRadar)
                    {
                        foreach (IntPtr addr in _addrRadar)
                        {
                            _memoryManager.ClearString(addr, targetString.Length);
                        }
                        await Task.Delay(16);
                    }
                }
                else
                {
                    _loopRadar = false;
                    UpdateLog(false, targetString);
                }
            }
            else
            {
                BtnRemoveRadar.BackColor = DefaultBackColor;
                BtnRemoveRadar.Text = "Remove Radar";
                UpdateLog(true, $"{targetString} (Loop OFF)");
            }
        }

        private async void BtnRemoveArtillery_Click(object sender, EventArgs e)
        {
            _loopArtillery = !_loopArtillery;
            string targetString = "MP_EARNED_ARTILLERY";

            if (_loopArtillery)
            {
                if (_addrArtillery.Count == 0)
                    _addrArtillery = _memoryManager.FindAllStringAddresses(targetString);

                if (_addrArtillery.Count > 0)
                {
                    BtnRemoveArtillery.BackColor = Color.LightGreen;
                    BtnRemoveArtillery.Text = "Artillery: ON";
                    UpdateLog(true, $"{targetString} ({_addrArtillery.Count} instancias encontradas)");

                    while (_loopArtillery)
                    {
                        foreach (IntPtr addr in _addrArtillery)
                        {
                            _memoryManager.ClearString(addr, targetString.Length);
                        }
                        await Task.Delay(16);
                    }
                }
                else
                {
                    _loopArtillery = false;
                    UpdateLog(false, targetString);
                }
            }
            else
            {
                BtnRemoveArtillery.BackColor = DefaultBackColor;
                BtnRemoveArtillery.Text = "Remove Artillery";
                UpdateLog(true, $"{targetString} (Loop OFF)");
            }
        }

        private async void BtnRemoveDogs_Click(object sender, EventArgs e)
        {
            _loopDogs = !_loopDogs;
            string targetString = "MP_EARNED_DOGS";

            if (_loopDogs)
            {
                if (_addrDogs.Count == 0)
                    _addrDogs = _memoryManager.FindAllStringAddresses(targetString);

                if (_addrDogs.Count > 0)
                {
                    BtnRemoveDogs.BackColor = Color.LightGreen;
                    BtnRemoveDogs.Text = "Dogs: ON";
                    UpdateLog(true, $"{targetString} ({_addrDogs.Count} instancias encontradas)");

                    while (_loopDogs)
                    {
                        foreach (IntPtr addr in _addrDogs)
                        {
                            _memoryManager.ClearString(addr, targetString.Length);
                        }
                        await Task.Delay(16);
                    }
                }
                else
                {
                    _loopDogs = false;
                    UpdateLog(false, targetString);
                }
            }
            else
            {
                BtnRemoveDogs.BackColor = DefaultBackColor;
                BtnRemoveDogs.Text = "Remove Dogs";
                UpdateLog(true, $"{targetString} (Loop OFF)");
            }
        }

        private async void BtnRemoveKillstreakN_Click(object sender, EventArgs e)
        {
            _loopKillstreakN = !_loopKillstreakN;
            string targetString = "MP_KILLSTREAK_N";

            if (_loopKillstreakN)
            {
                if (_addrKillstreakN.Count == 0)
                    _addrKillstreakN = _memoryManager.FindAllStringAddresses(targetString);

                if (_addrKillstreakN.Count > 0)
                {
                    BtnRemoveKillstreakN.BackColor = Color.LightGreen;
                    BtnRemoveKillstreakN.Text = "N-Streak: ON";
                    UpdateLog(true, $"{targetString} ({_addrKillstreakN.Count} instancias encontradas)");

                    while (_loopKillstreakN)
                    {
                        foreach (IntPtr addr in _addrKillstreakN)
                        {
                            _memoryManager.ClearString(addr, targetString.Length);
                        }
                        await Task.Delay(16);
                    }
                }
                else
                {
                    _loopKillstreakN = false;
                    UpdateLog(false, targetString);
                }
            }
            else
            {
                BtnRemoveKillstreakN.BackColor = DefaultBackColor;
                BtnRemoveKillstreakN.Text = "Remove N-Streak";
                UpdateLog(true, $"{targetString} (Loop OFF)");
            }
        }

        private void UpdateLog(bool success, string stringMessage)
        {
            if (success)
            {
                TxtLog.Text = $"Estado: {stringMessage}.";
            }
            else
            {
                TxtLog.Text = $"Fallo al modificar {stringMessage}. ¿No se encontró en memoria?";
            }
        }
    }

    public class MemoryManager
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, int dwSize, uint flNewProtect, out uint lpflOldProtect);

        private const int PROCESS_ALL_ACCESS = 0x1F0FFF;
        private IntPtr _processHandle = IntPtr.Zero;
        private ProcessModule _mainModule = null;

        public bool AttachToProcess(string processName)
        {
            Process[] processes = Process.GetProcessesByName(processName);
            if (processes.Length > 0)
            {
                _processHandle = OpenProcess(PROCESS_ALL_ACCESS, false, processes[0].Id);
                _mainModule = processes[0].MainModule;
                return _processHandle != IntPtr.Zero;
            }
            return false;
        }

        // =========================================================================
        // NUEVO MÉTODO: Encuentra TODAS las instancias del string en memoria
        // =========================================================================
        public List<IntPtr> FindAllStringAddresses(string searchString)
        {
            List<IntPtr> addresses = new List<IntPtr>();
            if (_processHandle == IntPtr.Zero || _mainModule == null) return addresses;

            byte[] pattern = Encoding.ASCII.GetBytes(searchString);
            byte[] buffer = new byte[_mainModule.ModuleMemorySize];

            if (ReadProcessMemory(_processHandle, _mainModule.BaseAddress, buffer, buffer.Length, out _))
            {
                for (int i = 0; i <= buffer.Length - pattern.Length; i++)
                {
                    bool found = true;
                    for (int j = 0; j < pattern.Length; j++)
                    {
                        if (buffer[i + j] != pattern[j])
                        {
                            found = false;
                            break;
                        }
                    }

                    if (found)
                    {
                        addresses.Add(IntPtr.Add(_mainModule.BaseAddress, i));
                    }
                }
            }
            return addresses;
        }

        public bool WriteString(IntPtr address, string text)
        {
            if (_processHandle == IntPtr.Zero || address == IntPtr.Zero) return false;

            byte[] buffer = Encoding.ASCII.GetBytes(text + "\0");

            VirtualProtectEx(_processHandle, address, buffer.Length, 0x40, out uint oldProtect);
            bool success = WriteProcessMemory(_processHandle, address, buffer, buffer.Length, out _);
            VirtualProtectEx(_processHandle, address, buffer.Length, oldProtect, out _);

            return success;
        }

        public bool ClearString(IntPtr address, int length)
        {
            if (_processHandle == IntPtr.Zero || address == IntPtr.Zero) return false;

            byte[] buffer = new byte[length];

            VirtualProtectEx(_processHandle, address, buffer.Length, 0x40, out uint oldProtect);
            bool success = WriteProcessMemory(_processHandle, address, buffer, buffer.Length, out _);
            VirtualProtectEx(_processHandle, address, buffer.Length, oldProtect, out _);

            return success;
        }
    }
}
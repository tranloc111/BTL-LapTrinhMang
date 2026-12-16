using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.Kho;

public sealed class KhoThietBi : IDeviceRepository
{
    private readonly SqliteDatabase _database;

    public KhoThietBi(SqliteDatabase database)
    {
        _database = database;
    }

    public void UpsertFromTelemetry(TelemetryData data, bool markOnline)
    {
        DateTime now = data.SentAt == default ? DateTime.Now : data.SentAt;
        string display = string.IsNullOrWhiteSpace(data.MachineName) ? data.DeviceCode : data.MachineName;
        string state = data.Alerts.Count > 0 ? DeviceState.Warning.ToString() : (markOnline ? DeviceState.Online.ToString() : DeviceState.Offline.ToString());
        HardwareInfo? phanCung = data.Hardware;

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();

        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO devices(
                    code, machine_code, display_name, machine_name, windows_user, ip_address, mac_address,
                    os_name, os_version, os_arch, status, allowed, pairing_token, first_seen, last_seen,
                    uptime_seconds, cpu_name, cpu_cores, cpu_threads, cpu_speed_ghz, ram_total_gb,
                    gpu_name, gpu_memory_mb, os_install_date, resolution, monitor_count, network_adapter)
                VALUES(
                    $code, $machineCode, $displayName, $machineName, $windowsUser, $ip, $mac,
                    $osName, $osVersion, $osArch, $status, 1, $token, $now, $now,
                    $uptime, $cpuName, $cpuCores, $cpuThreads, $cpuSpeed, $ramTotal,
                    $gpuName, $gpuMemory, $osInstall, $resolution, $monitorCount, $networkAdapter)
                ON CONFLICT(code) DO UPDATE SET
                    display_name = CASE WHEN devices.display_name = '' THEN excluded.display_name ELSE devices.display_name END,
                    machine_name = excluded.machine_name,
                    windows_user = excluded.windows_user,
                    ip_address = excluded.ip_address,
                    mac_address = CASE WHEN excluded.mac_address = '' THEN devices.mac_address ELSE excluded.mac_address END,
                    os_name = CASE WHEN excluded.os_name = '' THEN devices.os_name ELSE excluded.os_name END,
                    os_version = CASE WHEN excluded.os_version = '' THEN devices.os_version ELSE excluded.os_version END,
                    os_arch = CASE WHEN excluded.os_arch = '' THEN devices.os_arch ELSE excluded.os_arch END,
                    status = excluded.status,
                    last_seen = excluded.last_seen,
                    uptime_seconds = excluded.uptime_seconds,
                    cpu_name = CASE WHEN excluded.cpu_name = '' THEN devices.cpu_name ELSE excluded.cpu_name END,
                    cpu_cores = CASE WHEN excluded.cpu_cores = 0 THEN devices.cpu_cores ELSE excluded.cpu_cores END,
                    cpu_threads = CASE WHEN excluded.cpu_threads = 0 THEN devices.cpu_threads ELSE excluded.cpu_threads END,
                    cpu_speed_ghz = CASE WHEN excluded.cpu_speed_ghz = 0 THEN devices.cpu_speed_ghz ELSE excluded.cpu_speed_ghz END,
                    ram_total_gb = CASE WHEN excluded.ram_total_gb = 0 THEN devices.ram_total_gb ELSE excluded.ram_total_gb END,
                    gpu_name = CASE WHEN excluded.gpu_name = '' THEN devices.gpu_name ELSE excluded.gpu_name END,
                    gpu_memory_mb = COALESCE(excluded.gpu_memory_mb, devices.gpu_memory_mb),
                    os_install_date = COALESCE(excluded.os_install_date, devices.os_install_date),
                    resolution = CASE WHEN excluded.resolution = '' THEN devices.resolution ELSE excluded.resolution END,
                    monitor_count = CASE WHEN excluded.monitor_count = 0 THEN devices.monitor_count ELSE excluded.monitor_count END,
                    network_adapter = CASE WHEN excluded.network_adapter = '' THEN devices.network_adapter ELSE excluded.network_adapter END;
                """;
            lenh.Parameters.AddWithValue("$code", data.DeviceCode);
            lenh.Parameters.AddWithValue("$machineCode", string.IsNullOrWhiteSpace(data.MachineCode) ? data.DeviceCode : data.MachineCode);
            lenh.Parameters.AddWithValue("$displayName", display);
            lenh.Parameters.AddWithValue("$machineName", display);
            lenh.Parameters.AddWithValue("$windowsUser", data.WindowsUser ?? string.Empty);
            lenh.Parameters.AddWithValue("$ip", data.IpAddress ?? string.Empty);
            lenh.Parameters.AddWithValue("$mac", phanCung?.MacAddress ?? string.Empty);
            lenh.Parameters.AddWithValue("$osName", data.OsName ?? string.Empty);
            lenh.Parameters.AddWithValue("$osVersion", data.OsVersion ?? string.Empty);
            lenh.Parameters.AddWithValue("$osArch", data.OsArch ?? string.Empty);
            lenh.Parameters.AddWithValue("$status", state);
            lenh.Parameters.AddWithValue("$token", GetPairingTokenNoiBo(ketNoi, giaoDich, data.DeviceCode) ?? Guid.NewGuid().ToString("N"));
            lenh.Parameters.AddWithValue("$now", SqliteData.Iso(now));
            lenh.Parameters.AddWithValue("$uptime", data.UptimeSeconds);
            lenh.Parameters.AddWithValue("$cpuName", phanCung?.CpuName ?? string.Empty);
            lenh.Parameters.AddWithValue("$cpuCores", phanCung?.CpuCores ?? 0);
            lenh.Parameters.AddWithValue("$cpuThreads", phanCung?.CpuThreads ?? 0);
            lenh.Parameters.AddWithValue("$cpuSpeed", phanCung?.CpuSpeedGhz ?? 0);
            lenh.Parameters.AddWithValue("$ramTotal", phanCung?.RamTotalGb ?? 0);
            lenh.Parameters.AddWithValue("$gpuName", phanCung?.GpuName ?? string.Empty);
            lenh.Parameters.AddWithValue("$gpuMemory", phanCung?.GpuMemoryMb is null ? DBNull.Value : phanCung.GpuMemoryMb.Value);
            lenh.Parameters.AddWithValue("$osInstall", phanCung?.OsInstallDate is null ? DBNull.Value : SqliteData.Iso(phanCung.OsInstallDate.Value));
            lenh.Parameters.AddWithValue("$resolution", phanCung?.Resolution ?? string.Empty);
            lenh.Parameters.AddWithValue("$monitorCount", phanCung?.MonitorCount ?? 0);
            lenh.Parameters.AddWithValue("$networkAdapter", phanCung?.NetworkAdapter ?? string.Empty);
            lenh.ExecuteNonQuery();
        }

        if (phanCung is not null)
        {
            using (var xoa = ketNoi.CreateCommand())
            {
                xoa.Transaction = giaoDich;
                xoa.CommandText = "DELETE FROM device_disks WHERE device_code = $code; DELETE FROM device_peripherals WHERE device_code = $code;";
                xoa.Parameters.AddWithValue("$code", data.DeviceCode);
                xoa.ExecuteNonQuery();
            }

            foreach (DiskInfo oDia in phanCung.Disks)
            {
                using var them = ketNoi.CreateCommand();
                them.Transaction = giaoDich;
                them.CommandText = """
                    INSERT OR REPLACE INTO device_disks(device_code, name, total_gb, used_gb)
                    VALUES ($code, $name, $total, $used);
                    """;
                them.Parameters.AddWithValue("$code", data.DeviceCode);
                them.Parameters.AddWithValue("$name", oDia.Name);
                them.Parameters.AddWithValue("$total", oDia.TotalGb);
                them.Parameters.AddWithValue("$used", oDia.UsedGb);
                them.ExecuteNonQuery();
            }

            foreach (string thietBiNgoai in phanCung.Peripherals)
            {
                using var them = ketNoi.CreateCommand();
                them.Transaction = giaoDich;
                them.CommandText = "INSERT OR IGNORE INTO device_peripherals(device_code, name) VALUES ($code, $name);";
                them.Parameters.AddWithValue("$code", data.DeviceCode);
                them.Parameters.AddWithValue("$name", thietBiNgoai);
                them.ExecuteNonQuery();
            }
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<DeviceSummary> GetDevices(bool includeRevoked = false)
    {
        var ketQua = new List<DeviceSummary>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT d.code, d.display_name, d.ip_address, d.os_name, d.status, d.last_seen, d.group_code,
                   COALESCE(r.cpu, 0), COALESCE(r.ram, 0), COALESCE(r.disk, 0),
                   COALESCE(r.upload_mbps, 0) + COALESCE(r.download_mbps, 0), d.allowed
            FROM devices d
            LEFT JOIN resource_samples r ON r.id = (
                SELECT id FROM resource_samples WHERE device_code = d.code ORDER BY id DESC LIMIT 1)
            WHERE ($includeRevoked = 1 OR d.allowed = 1)
            ORDER BY d.code COLLATE NOCASE;
            """;
        lenh.Parameters.AddWithValue("$includeRevoked", includeRevoked ? 1 : 0);

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new DeviceSummary(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                SqliteData.Chuoi(doc.GetValue(3)),
                DocTrangThai(SqliteData.Chuoi(doc.GetValue(4))),
                SqliteData.SoThuc(doc.GetValue(7)),
                SqliteData.SoThuc(doc.GetValue(8)),
                SqliteData.SoThuc(doc.GetValue(9)),
                SqliteData.SoThuc(doc.GetValue(10)),
                SqliteData.DocThoiGian(doc.GetValue(5)),
                doc.IsDBNull(6) ? null : doc.GetString(6))
            {
                Allowed = SqliteData.Co(doc.GetValue(11))
            });
        }

        return ketQua;
    }

    public DeviceDetail? GetDevice(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        DeviceRow? dong = DocThietBi(ketNoi, deviceCode);
        if (dong is null)
        {
            return null;
        }

        var oDia = new List<DiskInfo>();
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText = "SELECT name, total_gb, used_gb FROM device_disks WHERE device_code = $code ORDER BY name;";
            lenh.Parameters.AddWithValue("$code", deviceCode);
            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                oDia.Add(new DiskInfo(
                    SqliteData.Chuoi(doc.GetValue(0)),
                    SqliteData.SoThuc(doc.GetValue(1)),
                    SqliteData.SoThuc(doc.GetValue(2))));
            }
        }

        var ngoaiVien = new List<string>();
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText = "SELECT name FROM device_peripherals WHERE device_code = $code ORDER BY name;";
            lenh.Parameters.AddWithValue("$code", deviceCode);
            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                ngoaiVien.Add(SqliteData.Chuoi(doc.GetValue(0)));
            }
        }

        var lichSu = new List<SendHistoryItem>();
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText = """
                SELECT recorded_at, cpu, ram FROM resource_samples
                WHERE device_code = $code ORDER BY id DESC LIMIT 12;
                """;
            lenh.Parameters.AddWithValue("$code", deviceCode);
            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                lichSu.Add(new SendHistoryItem(
                    SqliteData.DocThoiGian(doc.GetValue(0)),
                    true,
                    SqliteData.SoThuc(doc.GetValue(1)),
                    SqliteData.SoThuc(doc.GetValue(2)),
                    "Heartbeat và chỉ số tài nguyên"));
            }
        }

        var canhBao = DocCanhBaoCuaThietBi(ketNoi, deviceCode, 20);

        return new DeviceDetail(
            dong.Code,
            dong.DisplayName,
            dong.MachineName,
            dong.WindowsUser,
            dong.IpAddress,
            dong.MacAddress,
            dong.OsName,
            dong.OsVersion,
            dong.OsArch,
            DocTrangThai(dong.Status),
            dong.Allowed,
            dong.GroupCode,
            dong.LastSeen,
            dong.CpuName,
            dong.CpuCores,
            dong.CpuThreads,
            dong.CpuSpeedGhz,
            dong.RamTotalGb,
            dong.GpuName,
            dong.GpuMemoryMb,
            dong.OsInstallDate,
            dong.Resolution,
            dong.MonitorCount,
            dong.NetworkAdapter,
            oDia,
            ngoaiVien,
            lichSu,
            canhBao);
    }

    public IReadOnlyList<DeviceGroup> GetGroups()
    {
        var ketQua = new List<DeviceGroup>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT code, name FROM device_groups ORDER BY code;";
        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new DeviceGroup(SqliteData.Chuoi(doc.GetValue(0)), SqliteData.Chuoi(doc.GetValue(1))));
        }

        return ketQua;
    }

    public void AddGroup(string code, string name)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "INSERT INTO device_groups(code, name, created_at) VALUES ($code, $name, $at);";
        lenh.Parameters.AddWithValue("$code", code);
        lenh.Parameters.AddWithValue("$name", name);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.ExecuteNonQuery();
    }

    public bool RenameGroup(string code, string name)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE device_groups SET name = $name WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", code);
        lenh.Parameters.AddWithValue("$name", name);
        return lenh.ExecuteNonQuery() > 0;
    }

    public bool DeleteGroup(string code)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM device_groups WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", code);
        return lenh.ExecuteNonQuery() > 0;
    }

    public bool AssignGroup(string deviceCode, string? groupCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE devices SET group_code = $group WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        lenh.Parameters.AddWithValue("$group", groupCode is null ? DBNull.Value : groupCode);
        return lenh.ExecuteNonQuery() > 0;
    }

    public bool RenameDevice(string deviceCode, string displayName)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE devices SET display_name = $name WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        lenh.Parameters.AddWithValue("$name", displayName);
        return lenh.ExecuteNonQuery() > 0;
    }

    public bool DeleteDevice(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM devices WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        return lenh.ExecuteNonQuery() > 0;
    }

    public bool RevokeDevice(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "UPDATE devices SET allowed = 0, status = 'Offline' WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        return lenh.ExecuteNonQuery() > 0;
    }

    public string? FindDeviceCodeByToken(string pairingToken)
    {
        if (string.IsNullOrWhiteSpace(pairingToken))
        {
            return null;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT code FROM devices WHERE pairing_token = $token AND allowed = 1 LIMIT 1;";
        lenh.Parameters.AddWithValue("$token", pairingToken.Trim());
        object? ketQua = lenh.ExecuteScalar();
        return ketQua is null || ketQua is DBNull ? null : Convert.ToString(ketQua);
    }

    public string EnsureApprovedDevice(
        string machineCode,
        string machineName,
        string deviceCode,
        string pairingToken,
        string ipAddress,
        string osName,
        string osVersion,
        string windowsUser)
    {
        machineCode = (machineCode ?? string.Empty).Trim();
        string displayName = string.IsNullOrWhiteSpace(machineName) ? machineCode : machineName.Trim();
        DateTime now = DateTime.Now;

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();

        string? daCo;
        using (var tim = ketNoi.CreateCommand())
        {
            tim.Transaction = giaoDich;
            tim.CommandText = "SELECT code FROM devices WHERE machine_code = $machineCode LIMIT 1;";
            tim.Parameters.AddWithValue("$machineCode", machineCode);
            daCo = tim.ExecuteScalar() is { } giaTri && giaTri is not DBNull ? Convert.ToString(giaTri) : null;
        }

        if (daCo is null)
        {
            using var them = ketNoi.CreateCommand();
            them.Transaction = giaoDich;
            them.CommandText = """
                INSERT INTO devices(
                    code, machine_code, display_name, machine_name, windows_user, ip_address,
                    os_name, os_version, os_arch, status, allowed, pairing_token, first_seen, last_seen)
                VALUES ($code, $machineCode, $displayName, $displayName, $user, $ip,
                        $osName, $osVersion, 'x64 (64-bit)', 'Offline', 1, $token, $now, $now);
                """;
            them.Parameters.AddWithValue("$code", deviceCode);
            them.Parameters.AddWithValue("$machineCode", machineCode);
            them.Parameters.AddWithValue("$displayName", displayName);
            them.Parameters.AddWithValue("$user", windowsUser ?? string.Empty);
            them.Parameters.AddWithValue("$ip", ipAddress ?? string.Empty);
            them.Parameters.AddWithValue("$osName", osName ?? string.Empty);
            them.Parameters.AddWithValue("$osVersion", osVersion ?? string.Empty);
            them.Parameters.AddWithValue("$token", pairingToken);
            them.Parameters.AddWithValue("$now", SqliteData.Iso(now));
            them.ExecuteNonQuery();
            giaoDich.Commit();
            return deviceCode;
        }

        using (var capNhat = ketNoi.CreateCommand())
        {
            capNhat.Transaction = giaoDich;
            capNhat.CommandText = """
                UPDATE devices
                SET display_name = CASE WHEN display_name = '' THEN $displayName ELSE display_name END,
                    machine_name = CASE WHEN machine_name = '' THEN $displayName ELSE machine_name END,
                    windows_user = CASE WHEN $user = '' THEN windows_user ELSE $user END,
                    ip_address = CASE WHEN $ip = '' THEN ip_address ELSE $ip END,
                    os_name = CASE WHEN $osName = '' THEN os_name ELSE $osName END,
                    os_version = CASE WHEN $osVersion = '' THEN os_version ELSE $osVersion END,
                    allowed = 1,
                    pairing_token = $token
                WHERE code = $code;
                """;
            capNhat.Parameters.AddWithValue("$code", daCo);
            capNhat.Parameters.AddWithValue("$displayName", displayName);
            capNhat.Parameters.AddWithValue("$user", windowsUser ?? string.Empty);
            capNhat.Parameters.AddWithValue("$ip", ipAddress ?? string.Empty);
            capNhat.Parameters.AddWithValue("$osName", osName ?? string.Empty);
            capNhat.Parameters.AddWithValue("$osVersion", osVersion ?? string.Empty);
            capNhat.Parameters.AddWithValue("$token", pairingToken);
            capNhat.ExecuteNonQuery();
        }

        giaoDich.Commit();
        return daCo;
    }

    public string? GetPairingToken(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        return GetPairingTokenNoiBo(ketNoi, null, deviceCode);
    }

    public bool IsAllowed(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT allowed FROM devices WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        object? giaTri = lenh.ExecuteScalar();
        return giaTri is not null && giaTri is not DBNull && Convert.ToInt32(giaTri) == 1;
    }

    public string? FindDeviceCodeByMachineCode(string machineCode)
    {
        if (string.IsNullOrWhiteSpace(machineCode))
        {
            return null;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT code FROM devices WHERE machine_code = $machineCode LIMIT 1;";
        lenh.Parameters.AddWithValue("$machineCode", machineCode.Trim());
        object? ketQua = lenh.ExecuteScalar();
        return ketQua is null || ketQua is DBNull ? null : Convert.ToString(ketQua);
    }

    public bool MarkDisconnected(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE devices SET status = 'Offline'
            WHERE code = $code AND status <> 'Offline';
            """;
        lenh.Parameters.AddWithValue("$code", deviceCode);
        return lenh.ExecuteNonQuery() > 0;
    }

    public IReadOnlyList<string> MarkOffline(DateTime olderThan)
    {
        var maThietBi = new List<string>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();

        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                SELECT code FROM devices
                WHERE allowed = 1 AND status <> 'Offline' AND last_seen < $olderThan;
                """;
            lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                maThietBi.Add(SqliteData.Chuoi(doc.GetValue(0)));
            }
        }

        if (maThietBi.Count > 0)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                UPDATE devices SET status = 'Offline'
                WHERE allowed = 1 AND status <> 'Offline' AND last_seen < $olderThan;
                """;
            lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
        return maThietBi;
    }

    public void InsertStatusPoint(DateTime at, int online, int offline, int warning)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO system_status_samples(recorded_at, online, offline, warning)
            VALUES ($at, $online, $offline, $warning);
            """;
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
        lenh.Parameters.AddWithValue("$online", online);
        lenh.Parameters.AddWithValue("$offline", offline);
        lenh.Parameters.AddWithValue("$warning", warning);
        lenh.ExecuteNonQuery();
    }

    public void Cleanup(DateTime resourceOlderThan, DateTime alertOlderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        using var luuTru = ketNoi.CreateCommand();
        luuTru.Transaction = giaoDich;
        luuTru.CommandText = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'archived_alerts';";
        if (luuTru.ExecuteScalar() is not null)
        {
            luuTru.CommandText = "DELETE FROM archived_alerts WHERE created_at < $alert;";
            luuTru.Parameters.AddWithValue("$alert", SqliteData.Iso(alertOlderThan));
            luuTru.ExecuteNonQuery();
        }
        string[] cauLenh =
        {
            "DELETE FROM resource_samples WHERE recorded_at < $resource;",
            "DELETE FROM system_status_samples WHERE recorded_at < $resource;",
            "DELETE FROM alerts WHERE created_at < $alert;",
            "DELETE FROM process_snapshots WHERE captured_at < $resource;",
            "DELETE FROM network_cards WHERE captured_at < $resource;",
            "DELETE FROM screen_frames WHERE captured_at < $resource;",
            "DELETE FROM input_points WHERE recorded_at < $resource;",
            "DELETE FROM user_sessions WHERE started_at < $resource;",
            "DELETE FROM input_sessions WHERE started_at < $resource;"
        };

        foreach (string sql in cauLenh)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = sql;
            lenh.Parameters.AddWithValue("$resource", SqliteData.Iso(resourceOlderThan));
            lenh.Parameters.AddWithValue("$alert", SqliteData.Iso(alertOlderThan));
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    private static string? GetPairingTokenNoiBo(SqliteConnection ketNoi, SqliteTransaction? giaoDich, string deviceCode)
    {
        using var lenh = ketNoi.CreateCommand();
        lenh.Transaction = giaoDich;
        lenh.CommandText = "SELECT pairing_token FROM devices WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        object? giaTri = lenh.ExecuteScalar();
        return giaTri is null || giaTri is DBNull ? null : Convert.ToString(giaTri);
    }

    private static DeviceRow? DocThietBi(SqliteConnection ketNoi, string deviceCode)
    {
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT code, display_name, machine_name, windows_user, ip_address, mac_address,
                   os_name, os_version, os_arch, status, allowed, group_code, last_seen,
                   cpu_name, cpu_cores, cpu_threads, cpu_speed_ghz, ram_total_gb, gpu_name,
                   gpu_memory_mb, os_install_date, resolution, monitor_count, network_adapter
            FROM devices WHERE code = $code LIMIT 1;
            """;
        lenh.Parameters.AddWithValue("$code", deviceCode);
        using SqliteDataReader doc = lenh.ExecuteReader();
        if (!doc.Read())
        {
            return null;
        }

        return new DeviceRow(
            SqliteData.Chuoi(doc.GetValue(0)),
            SqliteData.Chuoi(doc.GetValue(1)),
            SqliteData.Chuoi(doc.GetValue(2)),
            SqliteData.Chuoi(doc.GetValue(3)),
            SqliteData.Chuoi(doc.GetValue(4)),
            SqliteData.Chuoi(doc.GetValue(5)),
            SqliteData.Chuoi(doc.GetValue(6)),
            SqliteData.Chuoi(doc.GetValue(7)),
            SqliteData.Chuoi(doc.GetValue(8)),
            SqliteData.Chuoi(doc.GetValue(9)),
            SqliteData.Co(doc.GetValue(10)),
            doc.IsDBNull(11) ? null : doc.GetString(11),
            SqliteData.DocThoiGian(doc.GetValue(12)),
            SqliteData.Chuoi(doc.GetValue(13)),
            SqliteData.SoNguyen(doc.GetValue(14)),
            SqliteData.SoNguyen(doc.GetValue(15)),
            SqliteData.SoThuc(doc.GetValue(16)),
            SqliteData.SoThuc(doc.GetValue(17)),
            SqliteData.Chuoi(doc.GetValue(18)),
            doc.IsDBNull(19) ? null : SqliteData.SoThuc(doc.GetValue(19)),
            SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(20) ? null : doc.GetString(20)),
            SqliteData.Chuoi(doc.GetValue(21)),
            SqliteData.SoNguyen(doc.GetValue(22)),
            SqliteData.Chuoi(doc.GetValue(23)));
    }

    private static IReadOnlyList<AlertRecord> DocCanhBaoCuaThietBi(SqliteConnection ketNoi, string deviceCode, int limit)
    {
        var ketQua = new List<AlertRecord>();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT alert_code, device_code, content, severity, created_at, is_processed, source, type,
                   observed_value, reason, snapshot, status, processed_at, processed_by
            FROM alerts WHERE device_code = $code ORDER BY created_at DESC LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$code", deviceCode);
        lenh.Parameters.AddWithValue("$limit", limit);

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            string ma = SqliteData.Chuoi(doc.GetValue(0));
            ketQua.Add(new AlertRecord(
                ma,
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                DocMucDo(SqliteData.Chuoi(doc.GetValue(3))),
                SqliteData.DocThoiGian(doc.GetValue(4)),
                SqliteData.Co(doc.GetValue(5)),
                SqliteData.Chuoi(doc.GetValue(6)),
                SqliteData.Chuoi(doc.GetValue(7)),
                SqliteData.Chuoi(doc.GetValue(8)),
                SqliteData.Chuoi(doc.GetValue(9)),
                SqliteData.Chuoi(doc.GetValue(10)),
                SqliteData.Chuoi(doc.GetValue(11)),
                SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(12) ? null : doc.GetString(12)),
                doc.IsDBNull(13) ? null : doc.GetString(13),
                Array.Empty<(DateTime, string)>()));
        }

        return ketQua;
    }

    public static DeviceState DocTrangThai(string giaTri) =>
        Enum.TryParse(giaTri, true, out DeviceState trangThai) ? trangThai : DeviceState.Offline;

    public static AlertSeverity DocMucDo(string giaTri) =>
        Enum.TryParse(giaTri, true, out AlertSeverity mucDo) ? mucDo : AlertSeverity.Warning;

    private sealed record DeviceRow(
        string Code,
        string DisplayName,
        string MachineName,
        string WindowsUser,
        string IpAddress,
        string MacAddress,
        string OsName,
        string OsVersion,
        string OsArch,
        string Status,
        bool Allowed,
        string? GroupCode,
        DateTime LastSeen,
        string CpuName,
        int CpuCores,
        int CpuThreads,
        double CpuSpeedGhz,
        double RamTotalGb,
        string GpuName,
        double? GpuMemoryMb,
        DateTime? OsInstallDate,
        string Resolution,
        int MonitorCount,
        string NetworkAdapter);
}

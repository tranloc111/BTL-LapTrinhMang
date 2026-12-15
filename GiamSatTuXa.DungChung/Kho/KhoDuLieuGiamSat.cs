using GiamSatTuXa.DungChung.DuLieu;
using GiamSatTuXa.DungChung.MoHinh;
using Microsoft.Data.Sqlite;

namespace GiamSatTuXa.DungChung.Kho;

public sealed class KhoDuLieuGiamSat : ITelemetryRepository, IAlertRepository, IPairingRepository, IActivityRepository, IScreenRepository, IServerStatusRepository
{
    private static readonly string PhienBanMacDinh = typeof(KhoDuLieuGiamSat).Assembly.GetName().Version!.ToString(3);
    private readonly SqliteDatabase _database;

    public KhoDuLieuGiamSat(SqliteDatabase database)
    {
        _database = database;
    }

    // ---------------- Telemetry ----------------

    public void Insert(string deviceCode, TelemetryData data)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO resource_samples(device_code, recorded_at, cpu, ram, disk, disk_read_mbps,
                                         disk_write_mbps, upload_mbps, download_mbps, uptime_seconds,
                                         temperature_c)
            VALUES ($device, $at, $cpu, $ram, $disk, $read, $write, $upload, $download, $uptime, $temp);
            """;
        lenh.Parameters.AddWithValue("$device", deviceCode);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(data.SentAt == default ? DateTime.Now : data.SentAt));
        lenh.Parameters.AddWithValue("$cpu", data.CpuPercent);
        lenh.Parameters.AddWithValue("$ram", data.RamPercent);
        lenh.Parameters.AddWithValue("$disk", data.DiskPercent);
        lenh.Parameters.AddWithValue("$read", data.DiskReadMbps);
        lenh.Parameters.AddWithValue("$write", data.DiskWriteMbps);
        lenh.Parameters.AddWithValue("$upload", data.UploadMbps);
        lenh.Parameters.AddWithValue("$download", data.DownloadMbps);
        lenh.Parameters.AddWithValue("$uptime", data.UptimeSeconds);
        lenh.Parameters.AddWithValue("$temp", data.TemperatureC is { } nhietDo ? nhietDo : DBNull.Value);
        lenh.ExecuteNonQuery();
    }

    public IReadOnlyList<ResourceSample> GetRecentGlobal(int count)
    {
        var ketQua = new List<ResourceSample>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT recorded_at, device_code, cpu, ram, disk, disk_read_mbps, disk_write_mbps,
                   upload_mbps, download_mbps, uptime_seconds, temperature_c
            FROM resource_samples ORDER BY id DESC LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(count, 1, 5000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(DocMau(doc));
        }

        ketQua.Reverse();
        return ketQua;
    }

    public IReadOnlyList<ResourceSample> Query(
        string? deviceCode,
        string? groupCode,
        DateTime from,
        DateTime to,
        int maxRows = 5000)
    {
        var ketQua = new List<ResourceSample>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT r.recorded_at, r.device_code, r.cpu, r.ram, r.disk, r.disk_read_mbps, r.disk_write_mbps,
                   r.upload_mbps, r.download_mbps, r.uptime_seconds, r.temperature_c
            FROM resource_samples r
            JOIN devices d ON d.code = r.device_code
            WHERE r.recorded_at >= $from AND r.recorded_at <= $to
              AND ($device IS NULL OR r.device_code = $device)
              AND ($group IS NULL OR d.group_code = $group)
            ORDER BY r.recorded_at DESC
            LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$device", string.IsNullOrWhiteSpace(deviceCode) ? DBNull.Value : deviceCode);
        lenh.Parameters.AddWithValue("$group", string.IsNullOrWhiteSpace(groupCode) ? DBNull.Value : groupCode);
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(maxRows, 1, 20_000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(DocMau(doc));
        }

        return ketQua;
    }

    public IReadOnlyList<StatusPoint> GetStatusHistory(int count)
    {
        var ketQua = new List<StatusPoint>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT recorded_at, online, offline, warning FROM system_status_samples
            ORDER BY id DESC LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(count, 1, 5000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new StatusPoint(
                SqliteData.DocThoiGian(doc.GetValue(0)),
                doc.GetInt32(1),
                doc.GetInt32(2),
                doc.GetInt32(3)));
        }

        ketQua.Reverse();
        return ketQua;
    }

    public IReadOnlyList<StatusPoint> GetStatusHistory(DateTime from, DateTime to)
    {
        var ketQua = new List<StatusPoint>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT recorded_at, online, offline, warning FROM system_status_samples
            WHERE recorded_at >= $from AND recorded_at <= $to
            ORDER BY recorded_at ASC;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new StatusPoint(
                SqliteData.DocThoiGian(doc.GetValue(0)),
                doc.GetInt32(1),
                doc.GetInt32(2),
                doc.GetInt32(3)));
        }

        return ketQua;
    }

    // ---------------- Alerts ----------------

    public string Insert(
        string deviceCode,
        string content,
        AlertSeverity severity,
        string source,
        string type,
        string observedValue,
        string reason,
        string snapshot,
        DateTime createdAt,
        IEnumerable<string>? timeline = null)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();

        // Mã có timestamp + đoạn GUID để không trùng khi nhiều Client tạo cảnh báo cùng lúc.
        string ma = "CB-" + DateTime.Now.ToString("yyMMddHHmmssfff") + "-" + Guid.NewGuid().ToString("N")[..6];
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO alerts(alert_code, device_code, content, severity, created_at, is_processed,
                                   source, type, observed_value, reason, snapshot, status)
                VALUES ($code, $device, $content, $severity, $at, 0, $source, $type,
                        $observed, $reason, $snapshot, 'Chưa xử lý');
                """;
            lenh.Parameters.AddWithValue("$code", ma);
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$content", content);
            lenh.Parameters.AddWithValue("$severity", severity.ToString());
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(createdAt));
            lenh.Parameters.AddWithValue("$source", string.IsNullOrWhiteSpace(source) ? "Client" : source);
            lenh.Parameters.AddWithValue("$type", string.IsNullOrWhiteSpace(type) ? "Khác" : type);
            lenh.Parameters.AddWithValue("$observed", observedValue ?? "—");
            lenh.Parameters.AddWithValue("$reason", reason ?? string.Empty);
            lenh.Parameters.AddWithValue("$snapshot", snapshot ?? string.Empty);
            lenh.ExecuteNonQuery();
        }

        if (timeline is not null)
        {
            foreach (string dong in timeline.Where(d => !string.IsNullOrWhiteSpace(d)))
            {
                using var lenh = ketNoi.CreateCommand();
                lenh.Transaction = giaoDich;
                lenh.CommandText = "INSERT INTO alert_timeline(alert_code, at, content) VALUES ($code, $at, $content);";
                lenh.Parameters.AddWithValue("$code", ma);
                lenh.Parameters.AddWithValue("$at", SqliteData.Iso(createdAt));
                lenh.Parameters.AddWithValue("$content", dong);
                lenh.ExecuteNonQuery();
            }
        }

        giaoDich.Commit();
        return ma;
    }

    public bool HasRecent(string deviceCode, string type, int minutes)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT COUNT(*) FROM alerts
            WHERE device_code = $device AND type = $type AND created_at >= $since;
            """;
        lenh.Parameters.AddWithValue("$device", deviceCode);
        lenh.Parameters.AddWithValue("$type", type);
        lenh.Parameters.AddWithValue("$since", SqliteData.Iso(DateTime.Now.AddMinutes(-Math.Max(1, minutes))));
        return Convert.ToInt32(lenh.ExecuteScalar()) > 0;
    }

    public IReadOnlyList<AlertRecord> GetRecent(int count) => GetAlerts($"ORDER BY created_at DESC LIMIT {Math.Clamp(count, 1, 5000)}");

    IReadOnlyList<AlertRecord> IAlertRepository.GetAll() => GetAlerts("ORDER BY created_at DESC LIMIT 5000");

    AlertRecord? IAlertRepository.Get(string code)
    {
        IReadOnlyList<AlertRecord> ds = GetAlerts("LIMIT 1", code);
        return ds.FirstOrDefault();
    }

    public bool UpdateStatus(string code, bool processed, string statusText, string processedBy, DateTime at)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                UPDATE alerts
                SET is_processed = $processed, status = $status, processed_at = $at, processed_by = $by
                WHERE alert_code = $code;
                """;
            lenh.Parameters.AddWithValue("$code", code);
            lenh.Parameters.AddWithValue("$processed", processed ? 1 : 0);
            lenh.Parameters.AddWithValue("$status", statusText);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
            lenh.Parameters.AddWithValue("$by", processedBy);
            if (lenh.ExecuteNonQuery() == 0)
            {
                giaoDich.Rollback();
                return false;
            }
        }

        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = giaoDich;
            lenh.CommandText = "INSERT INTO alert_timeline(alert_code, at, content) VALUES ($code, $at, $content);";
            lenh.Parameters.AddWithValue("$code", code);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
            lenh.Parameters.AddWithValue("$content", $"{processedBy}: {statusText}");
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
        return true;
    }

    void IAlertRepository.Cleanup(DateTime olderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM alerts WHERE created_at < $olderThan;";
        lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
        lenh.ExecuteNonQuery();
    }

    private IReadOnlyList<AlertRecord> GetAlerts(string tail, string? code = null)
    {
        var ketQua = new List<AlertRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        var timelines = new Dictionary<string, List<(DateTime At, string Content)>>(StringComparer.Ordinal);
        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.CommandText = $"""
                SELECT alert_code, device_code, content, severity, created_at, is_processed, source, type,
                       observed_value, reason, snapshot, status, processed_at, processed_by
                FROM alerts
                {(code is null ? string.Empty : "WHERE alert_code = $code")}
                {tail};
                """;
            if (code is not null)
            {
                lenh.Parameters.AddWithValue("$code", code);
            }

            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                ketQua.Add(new AlertRecord(
                    SqliteData.Chuoi(doc.GetValue(0)),
                    SqliteData.Chuoi(doc.GetValue(1)),
                    SqliteData.Chuoi(doc.GetValue(2)),
                    KhoThietBi.DocMucDo(SqliteData.Chuoi(doc.GetValue(3))),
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
        }

        if (ketQua.Count > 0)
        {
            using var lenh = ketNoi.CreateCommand();
            string maDanhSach = string.Join(",", ketQua.Select((_, i) => $"$m{i}"));
            lenh.CommandText = $"SELECT alert_code, at, content FROM alert_timeline WHERE alert_code IN ({maDanhSach}) ORDER BY at;";
            for (int i = 0; i < ketQua.Count; i++)
            {
                lenh.Parameters.AddWithValue($"$m{i}", ketQua[i].Code);
            }

            using SqliteDataReader doc = lenh.ExecuteReader();
            while (doc.Read())
            {
                string ma = SqliteData.Chuoi(doc.GetValue(0));
                if (!timelines.TryGetValue(ma, out List<(DateTime, string)>? ds))
                {
                    ds = new List<(DateTime, string)>();
                    timelines[ma] = ds;
                }

                ds.Add((SqliteData.DocThoiGian(doc.GetValue(1)), SqliteData.Chuoi(doc.GetValue(2))));
            }
        }

        return ketQua
            .Select(a => a with
            {
                Timeline = timelines.TryGetValue(a.Code, out List<(DateTime, string)>? ds)
                    ? ds
                    : Array.Empty<(DateTime, string)>()
            })
            .ToList();
    }

    // ---------------- Pairing ----------------

    public PairingRequestRecord CreatePending(
        string machineCode,
        string machineName,
        string ipAddress,
        string osName,
        string osVersion,
        string windowsUser)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();

        machineCode = machineCode.Trim();
        PairingRequestRecord? daCo = GetLatestByMachine(machineCode);
        if (daCo is not null && daCo.State == PairingState.Pending)
        {
            return daCo;
        }

        // Timestamp + GUID ngắn: an toàn khi nhiều Client xin ghép nối cùng thời điểm.
        string id = "GN-" + DateTime.Now.ToString("yyMMddHHmmssfff") + "-" + Guid.NewGuid().ToString("N")[..6];
        DateTime at = DateTime.Now;
        try
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.CommandText = """
                INSERT INTO pairing_requests(id, machine_code, machine_name, ip_address, os_name, os_version,
                                             windows_user, requested_at, status, device_code, pairing_token,
                                             processed_at, processed_by)
                VALUES ($id, $machineCode, $machineName, $ip, $osName, $osVersion, $user, $at,
                        'Pending', NULL, NULL, NULL, NULL);
                """;
            lenh.Parameters.AddWithValue("$id", id);
            lenh.Parameters.AddWithValue("$machineCode", machineCode);
            lenh.Parameters.AddWithValue("$machineName", machineName.Trim());
            lenh.Parameters.AddWithValue("$ip", ipAddress ?? string.Empty);
            lenh.Parameters.AddWithValue("$osName", osName ?? string.Empty);
            lenh.Parameters.AddWithValue("$osVersion", osVersion ?? string.Empty);
            lenh.Parameters.AddWithValue("$user", windowsUser ?? string.Empty);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
            lenh.ExecuteNonQuery();
        }
        catch (SqliteException loi) when (loi.SqliteExtendedErrorCode == 2067)
        {
            PairingRequestRecord? daTaoBoiLuongKhac = GetLatestByMachine(machineCode);
            if (daTaoBoiLuongKhac is not null && daTaoBoiLuongKhac.State == PairingState.Pending)
            {
                return daTaoBoiLuongKhac;
            }
            throw;
        }

        return ((IPairingRepository)this).Get(id)
            ?? throw new InvalidOperationException("Không tìm thấy yêu cầu ghép nối vừa tạo.");
    }

    PairingRequestRecord? IPairingRepository.Get(string id)
    {
        IReadOnlyList<PairingRequestRecord> ds = DocYeuCau("WHERE id = $id LIMIT 1", ("$id", id));
        return ds.FirstOrDefault();
    }

    public PairingRequestRecord? GetLatestByMachine(string machineCode)
    {
        // Yêu cầu đang chờ luôn được ưu tiên, kể cả khi đồng hồ vừa bị chỉnh lùi.
        IReadOnlyList<PairingRequestRecord> ds = DocYeuCau(
            "WHERE machine_code = $machine ORDER BY status = 'Pending' DESC, requested_at DESC, rowid DESC LIMIT 1",
            ("$machine", machineCode.Trim()));
        return ds.FirstOrDefault();
    }

    public PairingRequestRecord? FindByToken(string pairingToken)
    {
        if (string.IsNullOrWhiteSpace(pairingToken))
        {
            return null;
        }

        IReadOnlyList<PairingRequestRecord> ds = DocYeuCau(
            "WHERE pairing_token = $token LIMIT 1",
            ("$token", pairingToken));
        return ds.FirstOrDefault();
    }

    IReadOnlyList<PairingRequestRecord> IPairingRepository.GetAll() => DocYeuCau("ORDER BY requested_at DESC");

    public void Approve(string id, string deviceCode, string pairingToken, string processedBy, DateTime at)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE pairing_requests
            SET status = 'Approved', device_code = $device, pairing_token = $token,
                processed_at = $at, processed_by = $by
            WHERE id = $id;
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$device", deviceCode);
        lenh.Parameters.AddWithValue("$token", pairingToken);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
        lenh.Parameters.AddWithValue("$by", processedBy);
        lenh.ExecuteNonQuery();
    }

    public void Reject(string id, string processedBy, DateTime at)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE pairing_requests SET status = 'Rejected', processed_at = $at, processed_by = $by
            WHERE id = $id;
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
        lenh.Parameters.AddWithValue("$by", processedBy);
        lenh.ExecuteNonQuery();
    }

    public void Revoke(string id, string processedBy, DateTime at)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE pairing_requests SET status = 'Revoked', processed_at = $at, processed_by = $by
            WHERE id = $id;
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
        lenh.Parameters.AddWithValue("$by", processedBy);
        lenh.ExecuteNonQuery();
    }

    private IReadOnlyList<PairingRequestRecord> DocYeuCau(string tail, params (string Name, object? Value)[] thamSo)
    {
        var ketQua = new List<PairingRequestRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = $"""
            SELECT id, machine_code, machine_name, ip_address, os_name, os_version, windows_user,
                   requested_at, status, device_code, pairing_token, processed_at, processed_by
            FROM pairing_requests {tail};
            """;
        foreach ((string ten, object? giaTri) in thamSo)
        {
            lenh.Parameters.AddWithValue(ten, giaTri ?? DBNull.Value);
        }

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new PairingRequestRecord(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                SqliteData.Chuoi(doc.GetValue(3)),
                SqliteData.Chuoi(doc.GetValue(4)),
                SqliteData.Chuoi(doc.GetValue(5)),
                SqliteData.Chuoi(doc.GetValue(6)),
                SqliteData.DocThoiGian(doc.GetValue(7)),
                Enum.TryParse(SqliteData.Chuoi(doc.GetValue(8)), true, out PairingState state) ? state : PairingState.Pending,
                doc.IsDBNull(9) ? null : doc.GetString(9),
                doc.IsDBNull(10) ? null : doc.GetString(10),
                SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(11) ? null : doc.GetString(11)),
                doc.IsDBNull(12) ? null : doc.GetString(12)));
        }

        return ketQua;
    }

    // ---------------- Activity ----------------

    public void ReplaceProcesses(string deviceCode, DateTime capturedAt, IReadOnlyList<ProcessSample> processes)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        using (var xoa = ketNoi.CreateCommand())
        {
            xoa.Transaction = giaoDich;
            xoa.CommandText = "DELETE FROM process_snapshots WHERE device_code = $device;";
            xoa.Parameters.AddWithValue("$device", deviceCode);
            xoa.ExecuteNonQuery();
        }

        foreach (ProcessSample tienTrinh in processes)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO process_snapshots(device_code, captured_at, name, pid, cpu, ram_mb, status)
                VALUES ($device, $at, $name, $pid, $cpu, $ram, $status);
                """;
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(capturedAt));
            lenh.Parameters.AddWithValue("$name", tienTrinh.Name);
            lenh.Parameters.AddWithValue("$pid", tienTrinh.Pid);
            lenh.Parameters.AddWithValue("$cpu", tienTrinh.Cpu);
            lenh.Parameters.AddWithValue("$ram", tienTrinh.RamMb);
            lenh.Parameters.AddWithValue("$status", tienTrinh.Status);
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<ProcessSnapshot> GetProcesses(string deviceCode)
    {
        var ketQua = new List<ProcessSnapshot>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT name, pid, cpu, ram_mb, status FROM process_snapshots
            WHERE device_code = $device ORDER BY cpu DESC LIMIT 100;
            """;
        lenh.Parameters.AddWithValue("$device", deviceCode);
        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new ProcessSnapshot(
                SqliteData.Chuoi(doc.GetValue(0)),
                doc.GetInt32(1),
                SqliteData.SoThuc(doc.GetValue(2)),
                SqliteData.SoThuc(doc.GetValue(3)),
                SqliteData.Chuoi(doc.GetValue(4))));
        }

        return ketQua;
    }

    public void ReplaceNetworkCards(string deviceCode, DateTime capturedAt, IReadOnlyList<NetworkCardSample> cards)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        using (var xoa = ketNoi.CreateCommand())
        {
            xoa.Transaction = giaoDich;
            xoa.CommandText = "DELETE FROM network_cards WHERE device_code = $device;";
            xoa.Parameters.AddWithValue("$device", deviceCode);
            xoa.ExecuteNonQuery();
        }

        foreach (NetworkCardSample card in cards)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO network_cards(device_code, captured_at, name, ip_address, mac_address,
                                          upload_mbps, download_mbps, total_sent_mb, total_recv_mb)
                VALUES ($device, $at, $name, $ip, $mac, $upload, $download, $sent, $recv);
                """;
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(capturedAt));
            lenh.Parameters.AddWithValue("$name", card.Name);
            lenh.Parameters.AddWithValue("$ip", card.IpAddress);
            lenh.Parameters.AddWithValue("$mac", card.MacAddress);
            lenh.Parameters.AddWithValue("$upload", card.UploadMbps);
            lenh.Parameters.AddWithValue("$download", card.DownloadMbps);
            lenh.Parameters.AddWithValue("$sent", card.TotalSentMb);
            lenh.Parameters.AddWithValue("$recv", card.TotalReceivedMb);
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<NetworkCardSnapshot> GetNetworkCards(string deviceCode)
    {
        var ketQua = new List<NetworkCardSnapshot>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT name, ip_address, mac_address, upload_mbps, download_mbps, total_sent_mb, total_recv_mb
            FROM network_cards WHERE device_code = $device ORDER BY id;
            """;
        lenh.Parameters.AddWithValue("$device", deviceCode);
        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new NetworkCardSnapshot(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                SqliteData.SoThuc(doc.GetValue(3)),
                SqliteData.SoThuc(doc.GetValue(4)),
                SqliteData.SoThuc(doc.GetValue(5)),
                SqliteData.SoThuc(doc.GetValue(6))));
        }

        return ketQua;
    }

    public void ReplaceUserSessions(string deviceCode, IReadOnlyList<UserSessionSample> sessions)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        foreach (UserSessionSample phien in sessions)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO user_sessions(id, device_code, windows_account, started_at, ended_at, status,
                                          lock_state, duration_seconds, active)
                VALUES ($id, $device, $account, $started, $ended, $status, $lock, $duration, $active)
                ON CONFLICT(id) DO UPDATE SET
                    ended_at = excluded.ended_at, status = excluded.status, lock_state = excluded.lock_state,
                    duration_seconds = excluded.duration_seconds, active = excluded.active;
                """;
            lenh.Parameters.AddWithValue("$id", phien.Id);
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$account", phien.WindowsAccount);
            lenh.Parameters.AddWithValue("$started", SqliteData.Iso(phien.StartedAt));
            lenh.Parameters.AddWithValue("$ended", phien.EndedAt is null ? DBNull.Value : SqliteData.Iso(phien.EndedAt.Value));
            lenh.Parameters.AddWithValue("$status", phien.Status);
            lenh.Parameters.AddWithValue("$lock", phien.LockState);
            lenh.Parameters.AddWithValue("$duration", phien.DurationSeconds);
            lenh.Parameters.AddWithValue("$active", phien.Active ? 1 : 0);
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<UserSessionRecord> GetUserSessions()
    {
        var ketQua = new List<UserSessionRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT id, device_code, windows_account, started_at, ended_at, status, lock_state,
                   duration_seconds, active
            FROM user_sessions ORDER BY started_at DESC LIMIT 1000;
            """;
        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            DateTime started = SqliteData.DocThoiGian(doc.GetValue(3));
            DateTime? ended = SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(4) ? null : doc.GetString(4));
            long duration = SqliteData.SoNguyenDai(doc.GetValue(7));
            ketQua.Add(new UserSessionRecord(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                started,
                ended,
                SqliteData.Chuoi(doc.GetValue(5)),
                SqliteData.Chuoi(doc.GetValue(6)),
                duration > 0 ? TimeSpan.FromSeconds(duration) : (ended ?? DateTime.Now) - started,
                SqliteData.Co(doc.GetValue(8))));
        }

        return ketQua;
    }

    public void ReplaceInputSessions(string deviceCode, IReadOnlyList<InputSessionSample> sessions)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        foreach (InputSessionSample phien in sessions)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO input_sessions(id, device_code, user_name, started_at, ended_at, event_count,
                                           duration_seconds, status)
                VALUES ($id, $device, $user, $started, $ended, $events, $duration, $status)
                ON CONFLICT(id) DO UPDATE SET
                    ended_at = excluded.ended_at, event_count = excluded.event_count,
                    duration_seconds = excluded.duration_seconds, status = excluded.status;
                """;
            lenh.Parameters.AddWithValue("$id", phien.Id);
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$user", phien.UserName);
            lenh.Parameters.AddWithValue("$started", SqliteData.Iso(phien.StartedAt));
            lenh.Parameters.AddWithValue("$ended", phien.EndedAt is null ? DBNull.Value : SqliteData.Iso(phien.EndedAt.Value));
            lenh.Parameters.AddWithValue("$events", phien.EventCount);
            lenh.Parameters.AddWithValue("$duration", phien.DurationSeconds);
            lenh.Parameters.AddWithValue("$status", phien.Status);
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<InputSessionRecord> GetInputSessions(
        string? deviceCode,
        string? userName,
        DateTime from,
        DateTime to)
    {
        var ketQua = new List<InputSessionRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT s.id, s.device_code, d.display_name, s.user_name, s.started_at, s.ended_at,
                   s.event_count, s.duration_seconds, s.status
            FROM input_sessions s
            JOIN devices d ON d.code = s.device_code
            WHERE s.started_at >= $from AND s.started_at <= $to
              AND ($device IS NULL OR s.device_code = $device OR d.display_name LIKE $likeDevice ESCAPE '!')
              AND ($user IS NULL OR s.user_name LIKE $likeUser ESCAPE '!')
            ORDER BY s.started_at DESC LIMIT 2000;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$device", string.IsNullOrWhiteSpace(deviceCode) ? DBNull.Value : deviceCode);
        lenh.Parameters.AddWithValue("$likeDevice", SqliteData.MauTimKiem(deviceCode));
        lenh.Parameters.AddWithValue("$user", string.IsNullOrWhiteSpace(userName) ? DBNull.Value : userName);
        lenh.Parameters.AddWithValue("$likeUser", SqliteData.MauTimKiem(userName));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            DateTime started = SqliteData.DocThoiGian(doc.GetValue(4));
            DateTime? ended = SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(5) ? null : doc.GetString(5));
            long duration = SqliteData.SoNguyenDai(doc.GetValue(7));
            ketQua.Add(new InputSessionRecord(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                SqliteData.Chuoi(doc.GetValue(3)),
                started,
                ended,
                SqliteData.SoNguyen(doc.GetValue(6)),
                duration > 0 ? TimeSpan.FromSeconds(duration) : (ended ?? DateTime.Now) - started,
                SqliteData.Chuoi(doc.GetValue(8))));
        }

        return ketQua;
    }

    public void InsertInputPoints(string deviceCode, IEnumerable<InputPointSample> points)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        foreach (InputPointSample diem in points)
        {
            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO input_points(device_code, recorded_at, event_count)
                VALUES ($device, $at, $events);
                """;
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(diem.RecordedAt));
            lenh.Parameters.AddWithValue("$events", diem.EventCount);
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<InputPointRecord> GetInputHistory(DateTime from, DateTime to)
    {
        var ketQua = new List<InputPointRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT substr(recorded_at, 1, 13) AS gio, SUM(event_count), COUNT(DISTINCT device_code)
            FROM input_points
            WHERE recorded_at >= $from AND recorded_at <= $to
            GROUP BY gio ORDER BY gio;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            string gio = SqliteData.Chuoi(doc.GetValue(0));
            DateTime thoiGian = DateTime.TryParse(gio + ":00:00Z", null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime t)
                ? t.ToLocalTime()
                : DateTime.Now;
            ketQua.Add(new InputPointRecord(
                thoiGian,
                SqliteData.SoNguyen(doc.GetValue(1)),
                SqliteData.SoNguyen(doc.GetValue(2))));
        }

        return ketQua;
    }

    // ---------------- Hoạt động người dùng ----------------

    public void InsertActivities(string deviceCode, string windowsUser, IEnumerable<ActivitySample> activities)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        foreach (ActivitySample hoatDong in activities)
        {
            string process = (hoatDong.ProcessName ?? string.Empty).Trim();
            string title = (hoatDong.WindowTitle ?? string.Empty).Trim();
            if (process.Length == 0 && title.Length == 0)
            {
                continue;
            }

            DateTime at = hoatDong.ObservedAt == default ? DateTime.Now : hoatDong.ObservedAt;
            long maGanNhat = 0;
            string processGanNhat = string.Empty;
            string titleGanNhat = string.Empty;
            DateTime atGanNhat = default;

            using (var docLai = ketNoi.CreateCommand())
            {
                docLai.Transaction = giaoDich;
                docLai.CommandText = """
                    SELECT id, process_name, window_title, observed_at
                    FROM activity_samples
                    WHERE device_code = $device
                    ORDER BY id DESC LIMIT 1;
                    """;
                docLai.Parameters.AddWithValue("$device", deviceCode);
                using SqliteDataReader doc = docLai.ExecuteReader();
                if (doc.Read())
                {
                    maGanNhat = doc.GetInt64(0);
                    processGanNhat = SqliteData.Chuoi(doc.GetValue(1));
                    titleGanNhat = SqliteData.Chuoi(doc.GetValue(2));
                    atGanNhat = SqliteData.DocThoiGian(doc.GetValue(3));
                }
            }

            bool cungHoatDong = maGanNhat > 0
                && string.Equals(process, processGanNhat, StringComparison.OrdinalIgnoreCase)
                && string.Equals(title, titleGanNhat, StringComparison.Ordinal)
                && at >= atGanNhat
                && at - atGanNhat <= TimeSpan.FromMinutes(5);

            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            if (cungHoatDong)
            {
                // Cùng một cửa sổ: chỉ cập nhật mốc mới nhất, tránh lặp dòng trong dòng thời gian.
                lenh.CommandText = """
                    UPDATE activity_samples
                    SET observed_at = $at, windows_user = $user, idle_seconds = $idle
                    WHERE id = $id;
                    """;
                lenh.Parameters.AddWithValue("$id", maGanNhat);
            }
            else
            {
                lenh.CommandText = """
                    INSERT INTO activity_samples(device_code, windows_user, observed_at, process_name, window_title, idle_seconds)
                    VALUES ($device, $user, $at, $process, $title, $idle);
                    """;
                lenh.Parameters.AddWithValue("$device", deviceCode);
                lenh.Parameters.AddWithValue("$process", process);
                lenh.Parameters.AddWithValue("$title", title);
            }

            lenh.Parameters.AddWithValue("$user", (windowsUser ?? string.Empty).Trim());
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(at));
            lenh.Parameters.AddWithValue("$idle", Math.Max(0, hoatDong.IdleSeconds));
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<ActivityRecord> GetLatestActivities(DateTime from, DateTime to, int limit)
    {
        var ketQua = new List<ActivityRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT a.id, a.device_code, d.display_name, a.windows_user, a.observed_at,
                   a.process_name, a.window_title, a.idle_seconds
            FROM activity_samples a
            JOIN devices d ON d.code = a.device_code
            JOIN (
                SELECT device_code, MAX(id) AS max_id
                FROM activity_samples
                WHERE observed_at >= $from AND observed_at <= $to
                GROUP BY device_code
            ) moi ON moi.max_id = a.id
            ORDER BY a.observed_at DESC
            LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 1000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(DocHoatDong(doc));
        }

        return ketQua;
    }

    public IReadOnlyList<ActivityRecord> GetActivityHistory(
        string? deviceCode,
        DateTime from,
        DateTime to,
        int limit)
    {
        var ketQua = new List<ActivityRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT a.id, a.device_code, d.display_name, a.windows_user, a.observed_at,
                   a.process_name, a.window_title, a.idle_seconds
            FROM activity_samples a
            JOIN devices d ON d.code = a.device_code
            WHERE a.observed_at >= $from AND a.observed_at <= $to
              AND ($device IS NULL OR a.device_code = $device OR d.display_name LIKE $likeDevice ESCAPE '!')
            ORDER BY a.observed_at DESC, a.id DESC
            LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$device", string.IsNullOrWhiteSpace(deviceCode) ? DBNull.Value : deviceCode);
        lenh.Parameters.AddWithValue("$likeDevice", SqliteData.MauTimKiem(deviceCode));
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 5000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(DocHoatDong(doc));
        }

        return ketQua;
    }

    void IActivityRepository.CleanupActivities(DateTime olderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM activity_samples WHERE observed_at < $olderThan;";
        lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
        lenh.ExecuteNonQuery();
    }

    private static ActivityRecord DocHoatDong(SqliteDataReader doc) => new(
        doc.GetInt64(0),
        SqliteData.Chuoi(doc.GetValue(1)),
        SqliteData.Chuoi(doc.GetValue(2)),
        SqliteData.Chuoi(doc.GetValue(3)),
        SqliteData.DocThoiGian(doc.GetValue(4)),
        SqliteData.Chuoi(doc.GetValue(5)),
        SqliteData.Chuoi(doc.GetValue(6)),
        SqliteData.SoNguyen(doc.GetValue(7)));

    // ---------------- Keylog ----------------

    public void InsertKeylogs(string deviceCode, IEnumerable<KeylogEntrySample> entries)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using SqliteTransaction giaoDich = ketNoi.BeginTransaction();
        foreach (KeylogEntrySample doan in entries)
        {
            if (string.IsNullOrEmpty(doan.Text))
            {
                continue;
            }

            using var lenh = ketNoi.CreateCommand();
            lenh.Transaction = giaoDich;
            lenh.CommandText = """
                INSERT INTO keylog_entries(device_code, captured_at, window_title, process_name, text, key_count)
                VALUES ($device, $at, $title, $process, $text, $keys);
                """;
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(doan.CapturedAt));
            lenh.Parameters.AddWithValue("$title", doan.WindowTitle ?? string.Empty);
            lenh.Parameters.AddWithValue("$process", doan.ProcessName ?? string.Empty);
            lenh.Parameters.AddWithValue("$text", doan.Text);
            lenh.Parameters.AddWithValue("$keys", Math.Max(0, doan.KeyCount));
            lenh.ExecuteNonQuery();
        }

        giaoDich.Commit();
    }

    public IReadOnlyList<KeylogRecord> GetKeylogs(
        string? deviceCode,
        DateTime from,
        DateTime to,
        string? keyword,
        int limit)
    {
        var ketQua = new List<KeylogRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT k.id, k.device_code, d.display_name, d.windows_user, k.captured_at,
                   k.window_title, k.process_name, k.text, k.key_count
            FROM keylog_entries k
            JOIN devices d ON d.code = k.device_code
            WHERE k.captured_at >= $from AND k.captured_at <= $to
              AND ($device IS NULL OR k.device_code = $device OR d.display_name LIKE $likeDevice)
              AND ($likeKeyword IS NULL OR k.text LIKE $likeKeyword
                   OR k.window_title LIKE $likeKeyword
                   OR k.process_name LIKE $likeKeyword)
            ORDER BY k.captured_at DESC, k.id DESC
            LIMIT $limit;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$device", string.IsNullOrWhiteSpace(deviceCode) ? DBNull.Value : deviceCode);
        lenh.Parameters.AddWithValue("$likeDevice", string.IsNullOrWhiteSpace(deviceCode) ? DBNull.Value : $"%{deviceCode}%");
        lenh.Parameters.AddWithValue("$likeKeyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : $"%{keyword}%");
        lenh.Parameters.AddWithValue("$limit", Math.Clamp(limit, 1, 5000));

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new KeylogRecord(
                doc.GetInt64(0),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2)),
                SqliteData.Chuoi(doc.GetValue(3)),
                SqliteData.DocThoiGian(doc.GetValue(4)),
                SqliteData.Chuoi(doc.GetValue(5)),
                SqliteData.Chuoi(doc.GetValue(6)),
                SqliteData.Chuoi(doc.GetValue(7)),
                SqliteData.SoNguyen(doc.GetValue(8))));
        }

        return ketQua;
    }

    public IReadOnlyList<KeylogDeviceRecord> GetKeylogDevices(
        DateTime from,
        DateTime to,
        string? keyword)
    {
        var ketQua = new List<KeylogDeviceRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT k.device_code, d.display_name,
                   COALESCE(GROUP_CONCAT(DISTINCT NULLIF(TRIM(d.windows_user), '')), '—') AS users,
                   COUNT(*) AS segments,
                   COALESCE(SUM(k.key_count), 0) AS keys,
                   MAX(k.captured_at) AS last_at
            FROM keylog_entries k
            JOIN devices d ON d.code = k.device_code
            WHERE k.captured_at >= $from AND k.captured_at <= $to
              AND ($likeKeyword IS NULL OR k.text LIKE $likeKeyword
                   OR k.window_title LIKE $likeKeyword
                   OR k.process_name LIKE $likeKeyword)
            GROUP BY k.device_code, d.display_name
            ORDER BY last_at DESC;
            """;
        lenh.Parameters.AddWithValue("$from", SqliteData.Iso(from));
        lenh.Parameters.AddWithValue("$to", SqliteData.Iso(to));
        lenh.Parameters.AddWithValue("$likeKeyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : $"%{keyword.Trim()}%");

        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(new KeylogDeviceRecord(
                SqliteData.Chuoi(doc.GetValue(0)),
                SqliteData.Chuoi(doc.GetValue(1)),
                SqliteData.Chuoi(doc.GetValue(2), "—"),
                SqliteData.SoNguyen(doc.GetValue(3)),
                SqliteData.SoNguyen(doc.GetValue(4)),
                SqliteData.DocThoiGian(doc.GetValue(5))));
        }

        return ketQua;
    }

    void IActivityRepository.CleanupKeylogs(DateTime olderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "DELETE FROM keylog_entries WHERE captured_at < $olderThan;";
        lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
        lenh.ExecuteNonQuery();
    }

    // ---------------- Screen ----------------

    public IReadOnlyList<ScreenSessionRecord> GetSessions()
    {
        var ketQua = new List<ScreenSessionRecord>();
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT s.id, s.device_code, d.display_name, s.user_name, s.resolution, s.started_at,
                   s.ended_at, s.status, s.viewer
            FROM screen_sessions s
            JOIN devices d ON d.code = s.device_code
            WHERE s.status = 'Sharing' OR s.rowid IN (
                SELECT rowid FROM screen_sessions WHERE status = 'Ended'
                ORDER BY started_at DESC LIMIT 500
            )
            ORDER BY s.started_at DESC;
            """;
        using SqliteDataReader doc = lenh.ExecuteReader();
        while (doc.Read())
        {
            ketQua.Add(DocPhien(doc));
        }

        return ketQua;
    }

    ScreenSessionRecord? IScreenRepository.Get(string id)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT s.id, s.device_code, d.display_name, s.user_name, s.resolution, s.started_at,
                   s.ended_at, s.status, s.viewer
            FROM screen_sessions s JOIN devices d ON d.code = s.device_code
            WHERE s.id = $id LIMIT 1;
            """;
        lenh.Parameters.AddWithValue("$id", id);
        using SqliteDataReader doc = lenh.ExecuteReader();
        return doc.Read() ? DocPhien(doc) : null;
    }

    public string OpenSession(string deviceCode, string viewer)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        var thongTin = DocThongTinPhien(ketNoi, deviceCode);
        string id = TaoMaPhien();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO screen_sessions(id, device_code, user_name, resolution, started_at, ended_at, status, viewer)
            VALUES ($id, $device, $user, $resolution, $at, NULL, 'Sharing', $viewer);
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$device", deviceCode);
        lenh.Parameters.AddWithValue("$user", thongTin.User);
        lenh.Parameters.AddWithValue("$resolution", thongTin.Resolution);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.Parameters.AddWithValue("$viewer", viewer);
        lenh.ExecuteNonQuery();
        return id;
    }

    public bool EndSession(string id, string viewer)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE screen_sessions SET ended_at = $at, status = 'Ended', viewer = $viewer
            WHERE id = $id AND status = 'Sharing';
            """;
        lenh.Parameters.AddWithValue("$id", id);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.Parameters.AddWithValue("$viewer", viewer);
        return lenh.ExecuteNonQuery() > 0;
    }

    /// <summary>
    /// Client dừng stream màn hình (đóng socket/hết kết nối): đóng ngay các phiên
    /// "đang chia sẻ" của thiết bị để Quản trị không còn thấy phiên ma của máy đã off.
    /// </summary>
    public int EndSharingSessions(IReadOnlyCollection<string> deviceCodes)
    {
        if (deviceCodes is null || deviceCodes.Count == 0)
        {
            return 0;
        }

        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        var tenThamSo = new List<string>(deviceCodes.Count);
        int chiSo = 0;
        foreach (string ma in deviceCodes
                     .Where(ma => !string.IsNullOrWhiteSpace(ma))
                     .Distinct(StringComparer.Ordinal))
        {
            string thamSo = "$ma" + chiSo++;
            tenThamSo.Add(thamSo);
            lenh.Parameters.AddWithValue(thamSo, ma);
        }

        if (tenThamSo.Count == 0)
        {
            return 0;
        }

        lenh.CommandText = $"""
            UPDATE screen_sessions SET ended_at = $at, status = 'Ended'
            WHERE status = 'Sharing' AND device_code IN ({string.Join(", ", tenThamSo)});
            """;
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        return lenh.ExecuteNonQuery();
    }

    /// <summary>
    /// Dọn các phiên "đang chia sẻ" còn sót lại của thiết bị đã Offline (do Client bị
    /// tắt đột ngột trước khi kịp đóng phiên). Chạy định kỳ ở vòng heartbeat.
    /// </summary>
    public int EndSharingSessionsOfOfflineDevices(DateTime? startedBefore = null)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE screen_sessions SET ended_at = $at, status = 'Ended'
            WHERE status = 'Sharing'
              AND (device_code IN (SELECT code FROM devices WHERE allowed = 0)
                   OR (($before IS NULL OR started_at < $before)
                       AND device_code IN (SELECT code FROM devices WHERE status = 'Offline')));
            """;
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.Parameters.AddWithValue("$before", startedBefore is null ? DBNull.Value : SqliteData.Iso(startedBefore.Value));
        return lenh.ExecuteNonQuery();
    }

    /// <summary>
    /// Server khởi động lại: mọi kết nối của lần chạy trước đã đứt, nên các phiên
    /// "đang chia sẻ" còn lại đều là phiên ma — đóng hết để Client kết nối lại tạo
    /// phiên mới với thời gian bắt đầu đúng.
    /// </summary>
    public int EndAllSharingSessions()
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            UPDATE screen_sessions SET ended_at = $at, status = 'Ended'
            WHERE status = 'Sharing';
            """;
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        return lenh.ExecuteNonQuery();
    }

    public void EnsureStreamingSession(string deviceCode, string userName, string resolution)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using (var kiemTra = ketNoi.CreateCommand())
        {
            kiemTra.CommandText = "SELECT COUNT(*) FROM screen_sessions WHERE device_code = $device AND status = 'Sharing';";
            kiemTra.Parameters.AddWithValue("$device", deviceCode);
            if (Convert.ToInt32(kiemTra.ExecuteScalar()) > 0)
            {
                return;
            }
        }

        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO screen_sessions(id, device_code, user_name, resolution, started_at, ended_at, status, viewer)
            VALUES ($id, $device, $user, $resolution, $at, NULL, 'Sharing', 'Client Agent');
            """;
        lenh.Parameters.AddWithValue("$id", TaoMaPhien());
        lenh.Parameters.AddWithValue("$device", deviceCode);
        lenh.Parameters.AddWithValue("$user", string.IsNullOrWhiteSpace(userName) ? "—" : userName);
        lenh.Parameters.AddWithValue("$resolution", string.IsNullOrWhiteSpace(resolution) ? "—" : resolution);
        lenh.Parameters.AddWithValue("$at", SqliteData.Iso(DateTime.Now));
        lenh.ExecuteNonQuery();
    }

    public void InsertFrame(string deviceCode, DateTime capturedAt, byte[] jpeg)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var thanh = ketNoi.BeginTransaction();
        using (var xoa = ketNoi.CreateCommand())
        {
            // Chỉ giữ khung mới nhất mỗi thiết bị: màn hình chỉ xem khung hiện tại,
            // không xem lịch sử — tăng tần suất stream mà CSDL không phình.
            xoa.Transaction = thanh;
            xoa.CommandText = "DELETE FROM screen_frames WHERE device_code = $device;";
            xoa.Parameters.AddWithValue("$device", deviceCode);
            xoa.ExecuteNonQuery();
        }

        using (var lenh = ketNoi.CreateCommand())
        {
            lenh.Transaction = thanh;
            lenh.CommandText = "INSERT INTO screen_frames(device_code, captured_at, jpeg) VALUES ($device, $at, $jpeg);";
            lenh.Parameters.AddWithValue("$device", deviceCode);
            lenh.Parameters.AddWithValue("$at", SqliteData.Iso(capturedAt));
            lenh.Parameters.Add("$jpeg", SqliteType.Blob).Value = jpeg;
            lenh.ExecuteNonQuery();
        }

        thanh.Commit();
    }

    public byte[]? GetLatestFrame(string deviceCode)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            SELECT f.jpeg FROM screen_frames f
            JOIN devices d ON d.code = f.device_code
            WHERE f.device_code = $device AND d.allowed = 1 AND d.status IN ('Online', 'Warning')
              AND EXISTS (
                  SELECT 1 FROM screen_sessions s
                  WHERE s.device_code = f.device_code AND s.status = 'Sharing'
                    AND f.captured_at >= s.started_at)
            ORDER BY f.id DESC LIMIT 1;
            """;
        lenh.Parameters.AddWithValue("$device", deviceCode);
        object? giaTri = lenh.ExecuteScalar();
        return giaTri is byte[] bytes ? bytes : null;
    }

    void IScreenRepository.Cleanup(DateTime olderThan)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            DELETE FROM screen_frames WHERE captured_at < $olderThan;
            DELETE FROM screen_sessions WHERE status = 'Ended' AND ended_at < $olderThan;
            """;
        lenh.Parameters.AddWithValue("$olderThan", SqliteData.Iso(olderThan));
        lenh.ExecuteNonQuery();
    }

    private static string TaoMaPhien() =>
        "PH-" + DateTime.Now.ToString("yyMMddHHmmssfff") + "-" + Guid.NewGuid().ToString("N")[..6];

    private static ScreenSessionRecord DocPhien(SqliteDataReader doc) => new(
        SqliteData.Chuoi(doc.GetValue(0)),
        SqliteData.Chuoi(doc.GetValue(1)),
        SqliteData.Chuoi(doc.GetValue(2)),
        SqliteData.Chuoi(doc.GetValue(3)),
        SqliteData.Chuoi(doc.GetValue(4)),
        SqliteData.DocThoiGian(doc.GetValue(5)),
        SqliteData.DocThoiGianKhongBatBuoc(doc.IsDBNull(6) ? null : doc.GetString(6)),
        Enum.TryParse(SqliteData.Chuoi(doc.GetValue(7)), true, out ScreenSessionState state) ? state : ScreenSessionState.Ended,
        SqliteData.Chuoi(doc.GetValue(8)));

    private static (string User, string Resolution) DocThongTinPhien(SqliteConnection ketNoi, string deviceCode)
    {
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT windows_user, resolution FROM devices WHERE code = $code;";
        lenh.Parameters.AddWithValue("$code", deviceCode);
        using SqliteDataReader doc = lenh.ExecuteReader();
        return doc.Read()
            ? (SqliteData.Chuoi(doc.GetValue(0), "—"), SqliteData.Chuoi(doc.GetValue(1), "—"))
            : ("—", "—");
    }

    // ---------------- Server status ----------------

    public void Heartbeat(DateTime startedAt, DateTime heartbeatAt, string version, string address, int dataPort, int screenPort)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = """
            INSERT INTO server_status(id, started_at, heartbeat_at, version, address, data_port, screen_port)
            VALUES (1, $started, $heartbeat, $version, $address, $dataPort, $screenPort)
            ON CONFLICT(id) DO UPDATE SET
                address = excluded.address,
                started_at = excluded.started_at,
                heartbeat_at = excluded.heartbeat_at,
                version = excluded.version,
                data_port = excluded.data_port,
                screen_port = excluded.screen_port;
            """;
        lenh.Parameters.AddWithValue("$started", SqliteData.Iso(startedAt));
        lenh.Parameters.AddWithValue("$heartbeat", SqliteData.Iso(heartbeatAt));
        lenh.Parameters.AddWithValue("$version", version);
        lenh.Parameters.AddWithValue("$address", address);
        lenh.Parameters.AddWithValue("$dataPort", dataPort);
        lenh.Parameters.AddWithValue("$screenPort", screenPort);
        lenh.ExecuteNonQuery();
    }

    public ServerInfoRecord Get(string fallbackAddress, int fallbackDataPort, int fallbackScreenPort)
    {
        using SqliteConnection ketNoi = _database.MoKetNoi();
        using var lenh = ketNoi.CreateCommand();
        lenh.CommandText = "SELECT heartbeat_at, version, data_port, screen_port, address FROM server_status WHERE id = 1;";
        using SqliteDataReader doc = lenh.ExecuteReader();
        if (!doc.Read())
        {
            return new ServerInfoRecord(fallbackAddress, fallbackDataPort, fallbackScreenPort, false, PhienBanMacDinh, DateTime.MinValue);
        }

        DateTime heartbeat = SqliteData.DocThoiGian(doc.GetValue(0));
        bool running = DateTime.Now - heartbeat < TimeSpan.FromSeconds(20);
        return new ServerInfoRecord(
            running ? SqliteData.Chuoi(doc.GetValue(4), fallbackAddress) : fallbackAddress,
            running ? doc.GetInt32(2) : fallbackDataPort,
            running ? doc.GetInt32(3) : fallbackScreenPort,
            running,
            SqliteData.Chuoi(doc.GetValue(1), PhienBanMacDinh),
            heartbeat);
    }

    private static ResourceSample DocMau(SqliteDataReader doc) => new(
        SqliteData.DocThoiGian(doc.GetValue(0)),
        SqliteData.Chuoi(doc.GetValue(1)),
        SqliteData.SoThuc(doc.GetValue(2)),
        SqliteData.SoThuc(doc.GetValue(3)),
        SqliteData.SoThuc(doc.GetValue(4)),
        SqliteData.SoThuc(doc.GetValue(5)),
        SqliteData.SoThuc(doc.GetValue(6)),
        SqliteData.SoThuc(doc.GetValue(7)),
        SqliteData.SoThuc(doc.GetValue(8)),
        SqliteData.SoNguyenDai(doc.GetValue(9)),
        DocNhietDo(doc, 10));

    /// <summary>Cột temperature_c nullable: NULL nghĩa là máy không có cảm biến.</summary>
    private static double? DocNhietDo(SqliteDataReader doc, int chiSo) =>
        doc.IsDBNull(chiSo) ? null : SqliteData.SoThuc(doc.GetValue(chiSo));
}

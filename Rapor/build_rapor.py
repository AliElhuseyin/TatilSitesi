# -*- coding: utf-8 -*-
import os
import re
import html
import subprocess

BASE_DIR = r"C:\Users\ALİ\.gemini\antigravity\scratch\TatilSitesiYonetimi_Guncel"
SQL_PATH = os.path.join(BASE_DIR, "Veritabani", "tatil_sitesi_db.sql")
RAPOR_DIR = os.path.join(BASE_DIR, "Rapor")
IMG_DIR = os.path.join(RAPOR_DIR, "ekran_goruntuleri")
os.makedirs(IMG_DIR, exist_ok=True)

with open(SQL_PATH, "r", encoding="utf-8") as f:
    full_sql = f.read()

SQL_KEYWORDS = {
    "DROP", "SCHEMA", "CASCADE", "CREATE", "TABLE", "SERIAL", "PRIMARY", "KEY",
    "VARCHAR", "NOT", "NULL", "INTEGER", "DEFAULT", "UNIQUE", "REFERENCES", "ON",
    "DELETE", "NUMERIC", "BOOLEAN", "FALSE", "TRUE", "TIMESTAMP", "DATE", "CHECK",
    "IN", "TEXT", "OR", "REPLACE", "FUNCTION", "RETURNS", "AS", "DECLARE", "BEGIN",
    "INSERT", "INTO", "VALUES", "RETURNING", "IF", "THEN", "ELSE", "ELSIF", "END",
    "RETURN", "LANGUAGE", "SELECT", "COALESCE", "SUM", "FROM", "WHERE", "AND",
    "RAISE", "EXCEPTION", "UPDATE", "SET", "TRIGGER", "AFTER", "BEFORE", "FOR",
    "EACH", "ROW", "EXECUTE", "INTERVAL", "CURRENT_DATE", "NOW", "LEFT", "JOIN"
}

def highlight_sql(code: str) -> str:
    lines_out = []
    for line in code.splitlines():
        comment_part = ""
        code_part = line
        # split -- comment outside single quotes
        in_str = False
        for i in range(len(line) - 1):
            if line[i] == "'":
                in_str = not in_str
            elif not in_str and line[i:i+2] == "--":
                code_part = line[:i]
                comment_part = line[i:]
                break

        escaped = html.escape(code_part)
        # highlight strings
        def repl_str(m):
            return f'<span class="sql-str">{m.group(0)}</span>'
        escaped = re.sub(r"&#x27;[^&#]*?(?:&#x27;)", repl_str, escaped)

        # highlight keywords outside tags
        parts = re.split(r"(<[^>]+>)", escaped)
        new_parts = []
        for p in parts:
            if p.startswith("<"):
                new_parts.append(p)
            else:
                def repl_kw(m):
                    w = m.group(0)
                    if w.upper() in SQL_KEYWORDS:
                        return f'<span class="sql-kw">{w}</span>'
                    return w
                p = re.sub(r"\b[A-Za-z_]+\b", repl_kw, p)
                p = re.sub(r"\b\d+(?:\.\d+)?\b", r'<span class="sql-num">\g<0></span>', p)
                new_parts.append(p)
        out = "".join(new_parts)
        if comment_part:
            out += f'<span class="sql-cmt">{html.escape(comment_part)}</span>'
        lines_out.append(out)
    return "\n".join(lines_out)

def highlight_csharp(code: str) -> str:
    cs_kw = {
        "using", "namespace", "public", "private", "static", "class", "void",
        "string", "int", "decimal", "object", "var", "new", "return", "try",
        "catch", "if", "else", "params", "bool"
    }
    lines_out = []
    for line in code.splitlines():
        comment_part = ""
        code_part = line
        if "//" in line and "://" not in line:
            idx = line.index("//")
            code_part = line[:idx]
            comment_part = line[idx:]
        escaped = html.escape(code_part)
        escaped = re.sub(r'&quot;[^&]*?&quot;', r'<span class="sql-str">\g<0></span>', escaped)
        parts = re.split(r"(<[^>]+>)", escaped)
        new_parts = []
        for p in parts:
            if p.startswith("<"):
                new_parts.append(p)
            else:
                def repl_kw(m):
                    w = m.group(0)
                    if w in cs_kw:
                        return f'<span class="sql-kw">{w}</span>'
                    return w
                p = re.sub(r"\b[A-Za-z_]+\b", repl_kw, p)
                new_parts.append(p)
        out = "".join(new_parts)
        if comment_part:
            out += f'<span class="sql-cmt">{html.escape(comment_part)}</span>'
        lines_out.append(out)
    return "\n".join(lines_out)

def render_table_svg(x, y, w, title, cols, header_bg="#1f4e78", bg="#f8fafc", border="#3b6d9c"):
    row_h = 16
    header_h = 24
    h = header_h + len(cols) * row_h + 6
    parts = [
        f'<g>',
        f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="4" fill="{bg}" stroke="{border}" stroke-width="1.4"/>',
        f'<rect x="{x}" y="{y}" width="{w}" height="{header_h}" rx="4" fill="{header_bg}"/>',
        f'<rect x="{x}" y="{y+header_h-4}" width="{w}" height="4" fill="{header_bg}"/>',
        f'<text x="{x + w/2}" y="{y + 16}" text-anchor="middle" fill="#ffffff" font-family="Segoe UI, Arial, sans-serif" font-size="11.5" font-weight="bold">{html.escape(title)}</text>'
    ]
    cy = y + header_h + 13
    for tag, col_name, col_type in cols:
        if tag:
            tag_color = "#b45309" if "PK" in tag else "#1d4ed8"
            parts.append(f'<text x="{x+6}" y="{cy}" fill="{tag_color}" font-family="Consolas, monospace" font-size="9.2" font-weight="bold">{tag}</text>')
        name_x = x + (46 if len(tag) > 2 else (34 if tag else 10))
        weight = "bold" if "PK" in tag else "normal"
        parts.append(f'<text x="{name_x}" y="{cy}" fill="#111827" font-family="Segoe UI, Arial, sans-serif" font-size="9.8" font-weight="{weight}">{html.escape(col_name)}</text>')
        parts.append(f'<text x="{x+w-6}" y="{cy}" text-anchor="end" fill="#4b5563" font-family="Consolas, monospace" font-size="8.8">{html.escape(col_type)}</text>')
        cy += row_h
    parts.append('</g>')
    return "\n".join(parts), h

def crow_many(x, y, direction="down"):
    # draws Crow's foot (0..N) at endpoint (x,y) coming from direction
    s = []
    if direction == "down": # arrow arrives going down into top of box
        s.append(f'<line x1="{x}" y1="{y-12}" x2="{x-6}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x}" y1="{y-12}" x2="{x+6}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x}" y1="{y-12}" x2="{x}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<circle cx="{x}" cy="{y-16}" r="3.2" fill="#ffffff" stroke="#334155" stroke-width="1.3"/>')
    elif direction == "up": # arrow arrives going up into bottom of box
        s.append(f'<line x1="{x}" y1="{y+12}" x2="{x-6}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x}" y1="{y+12}" x2="{x+6}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x}" y1="{y+12}" x2="{x}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<circle cx="{x}" cy="{y+16}" r="3.2" fill="#ffffff" stroke="#334155" stroke-width="1.3"/>')
    elif direction == "right": # arrow arrives going right into left of box
        s.append(f'<line x1="{x-12}" y1="{y}" x2="{x}" y2="{y-6}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x-12}" y1="{y}" x2="{x}" y2="{y+6}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x-12}" y1="{y}" x2="{x}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<circle cx="{x-16}" cy="{y}" r="3.2" fill="#ffffff" stroke="#334155" stroke-width="1.3"/>')
    elif direction == "left": # arrow arrives going left into right of box
        s.append(f'<line x1="{x+12}" y1="{y}" x2="{x}" y2="{y-6}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x+12}" y1="{y}" x2="{x}" y2="{y+6}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<line x1="{x+12}" y1="{y}" x2="{x}" y2="{y}" stroke="#334155" stroke-width="1.3"/>')
        s.append(f'<circle cx="{x+16}" cy="{y}" r="3.2" fill="#ffffff" stroke="#334155" stroke-width="1.3"/>')
    return "\n".join(s)

def crow_one(x, y, direction="down"):
    s = []
    if direction in ("down", "up"):
        off = 7 if direction == "down" else -7
        off2 = 11 if direction == "down" else -11
        s.append(f'<line x1="{x-6}" y1="{y+off}" x2="{x+6}" y2="{y+off}" stroke="#334155" stroke-width="1.5"/>')
        s.append(f'<line x1="{x-6}" y1="{y+off2}" x2="{x+6}" y2="{y+off2}" stroke="#334155" stroke-width="1.5"/>')
    else:
        off = 7 if direction == "right" else -7
        off2 = 11 if direction == "right" else -11
        s.append(f'<line x1="{x+off}" y1="{y-6}" x2="{x+off}" y2="{y+6}" stroke="#334155" stroke-width="1.5"/>')
        s.append(f'<line x1="{x+off2}" y1="{y-6}" x2="{x+off2}" y2="{y+6}" stroke="#334155" stroke-width="1.5"/>')
    return "\n".join(s)

def build_er_svg() -> str:
    elems = []
    # Band 1
    svg, _ = render_table_svg(18, 25, 195, "1. Daire", [
        ("PK", "DaireID", "SERIAL"),
        ("", "Blok (UQ)", "VARCHAR(10)"),
        ("", "No (UQ)", "INT"),
        ("", "Kat", "INT")
    ], "#1e40af", "#eff6ff", "#3b82f6")
    elems.append(svg) # y=25..119

    svg, _ = render_table_svg(305, 18, 210, "3. Oturan (Üst Varlık)", [
        ("PK", "OturanID", "SERIAL"),
        ("", "Ad", "VARCHAR(50)"),
        ("", "Soyad", "VARCHAR(50)"),
        ("", "Telefon", "VARCHAR(20)"),
        ("", "Tip", "VARCHAR(20)"),
        ("FK", "DaireID", "INT")
    ], "#b45309", "#fffbeb", "#d97706")
    elems.append(svg) # y=18..144

    svg, _ = render_table_svg(600, 14, 215, "13. Rezervasyon", [
        ("PK", "RezervasyonID", "SERIAL"),
        ("FK", "OturanID", "INT"),
        ("FK", "MekanID", "INT"),
        ("", "Baslangic", "TIMESTAMP"),
        ("", "Bitis", "TIMESTAMP"),
        ("", "KisiSayisi", "INT"),
        ("", "Durum", "VARCHAR(20)")
    ], "#991b1b", "#fef2f2", "#dc2626")
    elems.append(svg) # y=14..156

    svg, _ = render_table_svg(905, 25, 200, "6. Mekan (Üst Varlık)", [
        ("PK", "MekanID", "SERIAL"),
        ("", "Ad", "VARCHAR(100)"),
        ("", "Tip", "VARCHAR(50)")
    ], "#166534", "#f0fdf4", "#16a34a")
    elems.append(svg) # y=25..103

    # Band 2
    svg, _ = render_table_svg(18, 210, 205, "2. Aidat", [
        ("PK", "AidatID", "SERIAL"),
        ("FK", "DaireID", "INT"),
        ("", "Donem", "VARCHAR(20)"),
        ("", "Tutar", "NUMERIC"),
        ("", "OdenmeDurumu", "BOOLEAN"),
        ("", "OdenmeTarihi", "TIMESTAMP")
    ], "#1e40af", "#eff6ff", "#3b82f6")
    elems.append(svg) # y=210..336

    # IS-A Oturan triangle
    elems.append('<polygon points="410,170 382,216 438,216" fill="#fef3c7" stroke="#b45309" stroke-width="1.8"/>')
    elems.append('<text x="410" y="201" text-anchor="middle" fill="#92400e" font-family="Segoe UI, Arial" font-size="10.5" font-weight="bold">IS-A</text>')
    elems.append('<text x="410" y="213" text-anchor="middle" fill="#92400e" font-family="Segoe UI, Arial" font-size="8.5">(Kalıtım)</text>')

    svg, _ = render_table_svg(260, 252, 165, "4. AileReisi (Alt)", [
        ("PK,FK", "OturanID", "INT"),
        ("", "AileNo", "INT"),
        ("", "Borc", "NUMERIC")
    ], "#b45309", "#fffbeb", "#d97706")
    elems.append(svg) # y=252..330

    svg, _ = render_table_svg(445, 252, 165, "5. Misafir (Alt)", [
        ("PK,FK", "OturanID", "INT"),
        ("", "GelisTarihi", "DATE"),
        ("", "GidisTarihi", "DATE")
    ], "#b45309", "#fffbeb", "#d97706")
    elems.append(svg) # y=252..330

    # IS-A Mekan triangle
    elems.append('<polygon points="1005,134 977,180 1033,180" fill="#dcfce7" stroke="#166534" stroke-width="1.8"/>')
    elems.append('<text x="1005" y="165" text-anchor="middle" fill="#14532d" font-family="Segoe UI, Arial" font-size="10.5" font-weight="bold">IS-A</text>')
    elems.append('<text x="1005" y="177" text-anchor="middle" fill="#14532d" font-family="Segoe UI, Arial" font-size="8.5">(Kalıtım)</text>')

    svg, _ = render_table_svg(815, 222, 175, "7. Fitness (Alt)", [
        ("PK,FK", "MekanID", "INT"),
        ("", "Aciklama", "TEXT"),
        ("", "AletSayisi", "INT")
    ], "#166534", "#f0fdf4", "#16a34a")
    elems.append(svg) # y=222..300

    svg, _ = render_table_svg(1010, 222, 165, "8. Havuz (Alt)", [
        ("PK,FK", "MekanID", "INT"),
        ("", "Kapasite", "INT"),
        ("", "DerinlikCm", "INT")
    ], "#166534", "#f0fdf4", "#16a34a")
    elems.append(svg) # y=222..300

    # Band 3 (y=415)
    svg, _ = render_table_svg(18, 415, 195, "11. Odeme", [
        ("PK", "OdemeID", "SERIAL"),
        ("FK", "OturanID", "INT"),
        ("", "Tutar", "NUMERIC"),
        ("", "Tarih", "TIMESTAMP"),
        ("", "Tip", "VARCHAR(50)")
    ], "#6b21a8", "#faf5ff", "#9333ea")
    elems.append(svg) # y=415..525

    svg, _ = render_table_svg(265, 415, 195, "16. Servis", [
        ("PK", "ServisID", "SERIAL"),
        ("FK", "OturanID", "INT"),
        ("FK", "PersonelID", "INT"),
        ("", "Tarih", "TIMESTAMP"),
        ("", "Aciklama", "TEXT")
    ], "#6b21a8", "#faf5ff", "#9333ea")
    elems.append(svg) # y=415..525

    svg, _ = render_table_svg(515, 415, 205, "9. FitnessKullanim", [
        ("PK", "KullanimID", "SERIAL"),
        ("FK", "MekanID", "INT"),
        ("FK", "OturanID", "INT"),
        ("", "Tarih", "TIMESTAMP"),
        ("", "SureDakika", "INT"),
        ("", "Durum", "VARCHAR(50)")
    ], "#991b1b", "#fef2f2", "#dc2626")
    elems.append(svg) # y=415..541

    svg, _ = render_table_svg(775, 415, 205, "10. HavuzKullanim", [
        ("PK", "KullanimID", "SERIAL"),
        ("FK", "MekanID", "INT"),
        ("FK", "OturanID", "INT"),
        ("", "Tarih", "TIMESTAMP"),
        ("", "SureDakika", "INT"),
        ("", "Durum", "VARCHAR(50)")
    ], "#991b1b", "#fef2f2", "#dc2626")
    elems.append(svg) # y=415..541

    svg, _ = render_table_svg(1025, 415, 160, "15. Bakim", [
        ("PK", "BakimID", "SERIAL"),
        ("FK", "MekanID", "INT"),
        ("", "Aciklama", "TEXT"),
        ("", "Baslangic", "DATE"),
        ("", "Bitis", "DATE")
    ], "#166534", "#f0fdf4", "#16a34a")
    elems.append(svg) # y=415..525

    # Band 4 (y=615)
    svg, _ = render_table_svg(18, 605, 195, "12. OdemeLog", [
        ("PK", "LogID", "SERIAL"),
        ("", "OdemeID", "INT"),
        ("", "OturanID", "INT"),
        ("", "Tutar", "NUMERIC"),
        ("", "Tarih", "TIMESTAMP"),
        ("", "Aciklama", "TEXT")
    ], "#374151", "#f3f4f6", "#6b7280")
    elems.append(svg)

    svg, _ = render_table_svg(265, 620, 195, "14. Personel", [
        ("PK", "PersonelID", "SERIAL"),
        ("", "Ad", "VARCHAR(50)"),
        ("", "Soyad", "VARCHAR(50)"),
        ("", "Gorev", "VARCHAR(50)")
    ], "#6b21a8", "#faf5ff", "#9333ea")
    elems.append(svg)

    # Legend Box (bottom right)
    elems.append('''
    <g>
      <rect x="515" y="605" width="670" height="126" rx="6" fill="#ffffff" stroke="#cbd5e1" stroke-width="1.2"/>
      <text x="532" y="627" fill="#0f172a" font-family="Segoe UI, Arial" font-size="12" font-weight="bold">Gösterim Anahtarı (Crow's Foot &amp; Kalıtım — Toplam 16 Tablo)</text>
      <line x1="532" y1="635" x2="1165" y2="635" stroke="#e2e8f0" stroke-width="1"/>
      <line x1="535" y1="658" x2="605" y2="658" stroke="#334155" stroke-width="1.4"/>
      <line x1="542" y1="652" x2="542" y2="664" stroke="#334155" stroke-width="1.4"/>
      <line x1="546" y1="652" x2="546" y2="664" stroke="#334155" stroke-width="1.4"/>
      <circle cx="590" cy="658" r="3" fill="#fff" stroke="#334155" stroke-width="1.3"/>
      <line x1="594" y1="658" x2="605" y2="652" stroke="#334155" stroke-width="1.3"/>
      <line x1="594" y1="658" x2="605" y2="664" stroke="#334155" stroke-width="1.3"/>
      <text x="615" y="662" fill="#334155" font-family="Segoe UI, Arial" font-size="10.5">1 : 0..N Bire-Çok İlişki (Crow's Foot)</text>

      <polygon points="570,680 554,706 586,706" fill="#fef3c7" stroke="#b45309" stroke-width="1.5"/>
      <text x="570" y="701" text-anchor="middle" fill="#92400e" font-family="Segoe UI, Arial" font-size="8" font-weight="bold">IS-A</text>
      <text x="615" y="698" fill="#334155" font-family="Segoe UI, Arial" font-size="10.5">Genelleme / Kalıtım (1:1 Paylaşımlı PK &amp; FK: Oturan → AileReisi/Misafir, Mekan → Fitness/Havuz)</text>

      <line x1="870" y1="658" x2="930" y2="658" stroke="#64748b" stroke-width="1.4" stroke-dasharray="5,3"/>
      <text x="940" y="662" fill="#334155" font-family="Segoe UI, Arial" font-size="10.5">Trigger (Tetikleyici) Otomatik Log Akışı</text>

      <text x="535" y="722" fill="#b45309" font-family="Consolas, monospace" font-size="10" font-weight="bold">PK</text>
      <text x="556" y="722" fill="#334155" font-family="Segoe UI, Arial" font-size="10">: Birincil Anahtar   </text>
      <text x="665" y="722" fill="#1d4ed8" font-family="Consolas, monospace" font-size="10" font-weight="bold">FK</text>
      <text x="686" y="722" fill="#334155" font-family="Segoe UI, Arial" font-size="10">: Yabancı Anahtar   </text>
      <text x="795" y="722" fill="#b45309" font-family="Consolas, monospace" font-size="10" font-weight="bold">PK,FK</text>
      <text x="832" y="722" fill="#334155" font-family="Segoe UI, Arial" font-size="10">: Kalıtım Paylaşımlı Anahtar (1:1)</text>
    </g>
    ''')

    # ==================== CONNECTOR LINES ====================
    lines = []
    # 1. Daire (115, 119) -> Aidat (115, 210)
    lines.append('<line x1="115" y1="119" x2="115" y2="210" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(115, 119, "down"))
    lines.append(crow_many(115, 210, "down"))

    # 2. Daire (213, 72) -> Oturan (305, 72)
    lines.append('<line x1="213" y1="72" x2="305" y2="72" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(213, 72, "right"))
    lines.append(crow_many(305, 72, "right"))

    # 3. Oturan (515, 72) -> Rezervasyon (600, 72)
    lines.append('<line x1="515" y1="72" x2="600" y2="72" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(515, 72, "right"))
    lines.append(crow_many(600, 72, "right"))

    # 4. Mekan (905, 72) -> Rezervasyon (815, 72)
    lines.append('<line x1="905" y1="72" x2="815" y2="72" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(905, 72, "left"))
    lines.append(crow_many(815, 72, "left"))

    # 5. Kalitim 1: Oturan (410, 144) -> IS-A (410, 170) -> AileReisi (342, 252) & Misafir (527, 252)
    lines.append('<line x1="410" y1="144" x2="410" y2="170" stroke="#b45309" stroke-width="1.8"/>')
    lines.append('<polyline points="410,216 410,232 342,232 342,252" fill="none" stroke="#b45309" stroke-width="1.5"/>')
    lines.append('<polyline points="410,232 527,232 527,252" fill="none" stroke="#b45309" stroke-width="1.5"/>')

    # 6. Kalitim 2: Mekan (1005, 103) -> IS-A (1005, 134) -> Fitness (902, 222) & Havuz (1092, 222)
    lines.append('<line x1="1005" y1="103" x2="1005" y2="134" stroke="#166534" stroke-width="1.8"/>')
    lines.append('<polyline points="1005,180 1005,200 902,200 902,222" fill="none" stroke="#166534" stroke-width="1.5"/>')
    lines.append('<polyline points="1005,200 1092,200 1092,222" fill="none" stroke="#166534" stroke-width="1.5"/>')

    # 7. Mekan (1105, 65) -> Bakim (1105, 415) via right channel x=1190
    lines.append('<polyline points="1105,65 1190,65 1190,378 1105,378 1105,415" fill="none" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(1105, 65, "right"))
    lines.append(crow_many(1105, 415, "down"))

    # 8. Fitness (870, 300) -> FitnessKullanim (665, 415) via y=352
    lines.append('<polyline points="870,300 870,352 665,352 665,415" fill="none" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(870, 300, "down"))
    lines.append(crow_many(665, 415, "down"))

    # 9. Havuz (1060, 300) -> HavuzKullanim (920, 415) via y=352
    lines.append('<polyline points="1060,300 1060,352 920,352 920,415" fill="none" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(1060, 300, "down"))
    lines.append(crow_many(920, 415, "down"))

    # 10. Oturan (305, 130) -> vertical corridor x=241 -> horizontal bus y=378 -> Odeme, Servis, FitnessKullanim, HavuzKullanim
    lines.append('<polyline points="305,130 241,130 241,378" fill="none" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(305, 130, "left"))
    # bus line from x=115 to x=840 at y=378
    lines.append('<line x1="115" y1="378" x2="840" y2="378" stroke="#334155" stroke-width="1.4"/>')
    # drops to Odeme (115), Servis (362), FitnessKullanim (575), HavuzKullanim (840)
    for tx in (115, 362, 575, 840):
        lines.append(f'<line x1="{tx}" y1="378" x2="{tx}" y2="415" stroke="#334155" stroke-width="1.4"/>')
        lines.append(crow_many(tx, 415, "down"))

    # 11. Odeme (115, 525) -> OdemeLog (115, 605) dashed trigger
    lines.append('<line x1="115" y1="525" x2="115" y2="605" stroke="#64748b" stroke-width="1.4" stroke-dasharray="5,3"/>')
    lines.append('<polygon points="115,605 110,595 120,595" fill="#64748b"/>')
    lines.append('<text x="123" y="570" fill="#475569" font-family="Segoe UI, Arial" font-size="9.5" font-style="italic">trg_after_odeme_insert</text>')

    # 12. Personel (362, 620) -> Servis (362, 525)
    lines.append('<line x1="362" y1="620" x2="362" y2="525" stroke="#334155" stroke-width="1.4"/>')
    lines.append(crow_one(362, 620, "up"))
    lines.append(crow_many(362, 525, "up"))

    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1205 745" width="100%" style="background:#ffffff;border:1px solid #cbd5e1;border-radius:6px;">
{chr(10).join(lines)}
{chr(10).join(elems)}
</svg>'''

er_svg = build_er_svg()
with open(os.path.join(BASE_DIR, "Diyagram", "ER_Diyagrami_CrowsFoot.svg"), "w", encoding="utf-8") as f:
    f.write(er_svg)

def screenshot_slot(filename, title, caption):
    fpath = os.path.join(IMG_DIR, filename)
    if os.path.exists(fpath):
        return f'''
        <div class="shot-card">
          <h4>{html.escape(title)}</h4>
          <img src="ekran_goruntuleri/{filename}" style="max-width:100%;border:1px solid #cbd5e1;border-radius:4px;"/>
          <p class="caption">{html.escape(caption)}</p>
        </div>'''
    return f'''
    <div class="shot-placeholder">
      <div class="shot-title">{html.escape(title)}</div>
      <div class="shot-box">
        [ Ekran Görüntüsü Alanı — <code>{html.escape(filename)}</code> ]<br/>
        <span>Uygulamayı çalıştırdıktan sonra aldığınız ekran görüntüsünü bu bölüme ekleyiniz.</span>
      </div>
      <p class="caption">{html.escape(caption)}</p>
    </div>'''

cs_veritabani = '''public static class Veritabani
{
    public static string BaglantiCumlesi =
        "Server=localhost;Port=5432;Database=tatil_sitesi_db;User Id=postgres;Password=******;";

    public static DataTable Listele(string sqlQuery, params NpgsqlParameter[] parametreler)
    {
        using (var baglanti = BaglantiAl())
        using (var komut = new NpgsqlCommand(sqlQuery, baglanti))
        {
            if (parametreler != null && parametreler.Length > 0)
                komut.Parameters.AddRange(parametreler);
            using (var adaptor = new NpgsqlDataAdapter(komut))
            {
                DataTable dt = new DataTable();
                adaptor.Fill(dt);
                return dt;
            }
        }
    }
}'''

cs_fonksiyon_cagrilari = '''// 1) OturanForm.cs -> fn_ekle_oturan (Kalıtım: Oturan + AileReisi / Misafir)
object yeniID = Veritabani.SkalerCalistir(
    "SELECT fn_ekle_oturan(@ad, @soyad, @tel, @tip, @daireid, @aileno, @kalmagun)",
    new NpgsqlParameter("@ad", ad), new NpgsqlParameter("@soyad", soyad),
    new NpgsqlParameter("@tel", telefon), new NpgsqlParameter("@tip", tip),
    new NpgsqlParameter("@daireid", daireID), new NpgsqlParameter("@aileno", aileNoParam),
    new NpgsqlParameter("@kalmagun", kalmaGunParam));

// 2) HavuzForm.cs / FitnessForm.cs -> fn_hesap_aidat (Daire borç sorgulama)
object borcObj = Veritabani.SkalerCalistir(
    "SELECT fn_hesap_aidat(@daireid)", new NpgsqlParameter("@daireid", daireID));

// 3) HavuzForm.cs / FitnessForm.cs -> fn_ekle_kullanim (Borç kontrollü kullanım kaydı)
object sonucDurum = Veritabani.SkalerCalistir(
    "SELECT fn_ekle_kullanim(@mekanid, @oturanid, @sure)",
    new NpgsqlParameter("@mekanid", mekanID),
    new NpgsqlParameter("@oturanid", oturanID),
    new NpgsqlParameter("@sure", sure));

// 4) OdemeForm.cs -> fn_odeme_yap (Ödeme + Aidat kapatma + trg_after_odeme_insert)
object yeniOdemeID = Veritabani.SkalerCalistir(
    "SELECT fn_odeme_yap(@oturanid, @tutar, @tip)",
    new NpgsqlParameter("@oturanid", oturanID),
    new NpgsqlParameter("@tutar", tutar),
    new NpgsqlParameter("@tip", tip));'''

html_doc = f'''<!DOCTYPE html>
<html lang="tr">
<head>
<meta charset="UTF-8"/>
<title>BSM 211 Proje Raporu - Tatil Sitesi Yönetimi</title>
<style>
  @page {{
    size: A4;
    margin: 20mm 18mm 20mm 18mm;
  }}
  body {{
    font-family: "Times New Roman", Georgia, serif;
    font-size: 11.5pt;
    line-height: 1.55;
    color: #111827;
    margin: 0;
    padding: 0;
  }}
  .cover {{
    page-break-after: always;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    min-height: 245mm;
    border: 2px solid #1e3a5f;
    padding: 26mm 18mm;
    box-sizing: border-box;
  }}
  .cover-top {{
    text-align: center;
  }}
  .cover-top h1 {{
    font-size: 16pt;
    letter-spacing: 0.6px;
    margin: 0 0 6px 0;
    color: #0f172a;
  }}
  .cover-top h2 {{
    font-size: 13pt;
    font-weight: normal;
    margin: 4px 0;
    color: #1e293b;
  }}
  .cover-mid {{
    text-align: center;
    margin: 26mm 0;
    padding: 18px 12px;
    border-top: 2px solid #1e3a5f;
    border-bottom: 2px solid #1e3a5f;
  }}
  .cover-mid .course {{
    font-size: 13.5pt;
    font-style: italic;
    color: #334155;
    margin-bottom: 10px;
  }}
  .cover-mid .title {{
    font-size: 20pt;
    font-weight: bold;
    color: #1e3a5f;
    margin: 8px 0;
  }}
  .cover-mid .subtitle {{
    font-size: 12pt;
    color: #475569;
  }}
  .cover-info {{
    width: 100%;
    border-collapse: collapse;
    margin-top: 10px;
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 10pt;
  }}
  .cover-info th, .cover-info td {{
    border: 1px solid #cbd5e1;
    padding: 8px 10px;
    text-align: left;
  }}
  .cover-info th {{
    background: #1e3a5f;
    color: #ffffff;
  }}
  .cover-footer {{
    text-align: center;
    font-size: 10.5pt;
    color: #334155;
    margin-top: 16px;
  }}
  h2.section {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 14pt;
    color: #1e3a5f;
    border-bottom: 2px solid #1e3a5f;
    padding-bottom: 4px;
    margin-top: 22px;
    margin-bottom: 12px;
    page-break-after: avoid;
  }}
  h3 {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 11.8pt;
    color: #1e40af;
    margin-top: 16px;
    margin-bottom: 6px;
    page-break-after: avoid;
  }}
  p {{
    margin: 6px 0 10px 0;
    text-align: justify;
  }}
  ul, ol {{
    margin: 6px 0 12px 0;
    padding-left: 22px;
  }}
  li {{
    margin-bottom: 5px;
  }}
  table.data-table {{
    width: 100%;
    border-collapse: collapse;
    margin: 10px 0 16px 0;
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 9.8pt;
  }}
  table.data-table th, table.data-table td {{
    border: 1px solid #cbd5e1;
    padding: 7px 10px;
    text-align: left;
  }}
  table.data-table th {{
    background: #eff6ff;
    color: #1e3a5f;
  }}
  .schema-list {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 9.8pt;
    line-height: 1.65;
    background: #f8fafc;
    border: 1px solid #cbd5e1;
    border-radius: 6px;
    padding: 12px 16px 12px 34px;
  }}
  .schema-list li {{
    margin-bottom: 6px;
  }}
  .pk {{
    text-decoration: underline;
    font-weight: bold;
    color: #92400e;
  }}
  .fk {{
    font-style: italic;
    color: #1d4ed8;
  }}
  pre.code-block {{
    background: #1e1e1e;
    color: #e5e7eb;
    font-family: Consolas, "Courier New", monospace;
    font-size: 8.3pt;
    line-height: 1.42;
    padding: 12px 14px;
    border-radius: 6px;
    white-space: pre-wrap;
    word-break: break-word;
    margin: 8px 0 14px 0;
  }}
  .sql-kw {{ color: #569cd6; font-weight: bold; }}
  .sql-str {{ color: #ce9178; }}
  .sql-num {{ color: #b5cea8; }}
  .sql-cmt {{ color: #6a9955; font-style: italic; }}
  .item-card {{
    background: #f8fafc;
    border-left: 4px solid #1e3a5f;
    padding: 10px 14px;
    margin: 10px 0;
    border-radius: 0 6px 6px 0;
    page-break-inside: avoid;
  }}
  .item-card.trg {{
    border-left-color: #b45309;
    background: #fffbeb;
  }}
  .item-card h4 {{
    font-family: Consolas, monospace;
    font-size: 10.5pt;
    margin: 0 0 4px 0;
    color: #0f172a;
  }}
  .shot-card, .shot-placeholder {{
    margin: 12px 0 18px 0;
    page-break-inside: avoid;
  }}
  .shot-title {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-weight: bold;
    font-size: 10.5pt;
    color: #1e3a5f;
    margin-bottom: 6px;
  }}
  .shot-box {{
    border: 2px dashed #94a3b8;
    background: #f8fafc;
    border-radius: 6px;
    padding: 28px 16px;
    text-align: center;
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 10pt;
    color: #475569;
  }}
  .shot-box span {{
    display: inline-block;
    margin-top: 6px;
    font-size: 9pt;
    color: #64748b;
  }}
  .caption {{
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 9.2pt;
    color: #475569;
    margin-top: 5px;
  }}
  .page-break {{ page-break-before: always; }}
  .note-box {{
    background: #eff6ff;
    border: 1px solid #93c5fd;
    border-radius: 6px;
    padding: 10px 14px;
    font-family: "Segoe UI", Arial, sans-serif;
    font-size: 9.5pt;
    color: #1e3a8a;
    margin: 10px 0;
  }}
</style>
</head>
<body>

<!-- ==================== KAPAK SAYFASI ==================== -->
<div class="cover">
  <div class="cover-top">
    <h1>SAKARYA ÜNİVERSİTESİ</h1>
    <h2>BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ</h2>
    <h2>BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ</h2>
  </div>

  <div class="cover-mid">
    <div class="course">BSM 211 VERİTABANI YÖNETİM SİSTEMLERİ</div>
    <div class="title">TATİL SİTESİ YÖNETİM SİSTEMİ</div>
    <div class="subtitle">PROJE RAPORU (PostgreSQL &amp; C# Windows Forms — Database-First)</div>
  </div>

  <div>
    <table class="cover-info">
      <thead>
        <tr>
          <th>Öğrenci Numarası</th>
          <th>Adı Soyadı</th>
          <th>Şube</th>
          <th>E-Posta Adresi</th>
        </tr>
      </thead>
      <tbody>
        <tr>
          <td>B201210555</td>
          <td>Ali Elhüseyin</td>
          <td>1A</td>
          <td>ali.elhuseyin@ogr.sakarya.edu.tr</td>
        </tr>
      </tbody>
    </table>

    <div class="cover-footer">
      <p style="text-align:center;margin:10px 0 4px 0;"><strong>GitHub Deposu:</strong> https://github.com/AliElhuseyin/TatilSitesi.git</p>
      <p style="text-align:center;margin:0;"><strong>Dönem:</strong> 2026–2027 Güz Dönemi &nbsp;|&nbsp; <strong>Teslim Tarihi:</strong> Aralık 2026</p>
    </div>
  </div>
</div>

<!-- ==================== BÖLÜM a) ==================== -->
<h2 class="section">a) Uygulamanın Kısa Tanıtımı ve İş Kuralları</h2>

<h3>1. Giriş ve Projenin Amacı</h3>
<p>
  <strong>Tatil Sitesi Yönetim Sistemi</strong>, modern tatil sitelerindeki daire, aidat, site sakini (aile reisi ve misafir), sosyal tesis (havuz, fitness, restoran), ödeme, tesis kullanım, rezervasyon, personel ve bakım/servis süreçlerinin merkezi bir ilişkisel veritabanı üzerinde yönetilmesini amaçlayan masaüstü otomasyon yazılımıdır.
</p>
<p>
  Proje, ders kapsamında istenildiği üzere <strong>Database-First</strong> yaklaşımı ile geliştirilmiştir. Önce <strong>PostgreSQL</strong> üzerinde 3. Normal Form (3NF) ilkelerine uygun, iki farklı kalıtım hiyerarşisi içeren <strong>16 tablo</strong>, <strong>4 saklı yordam (fonksiyon)</strong> ve <strong>4 tetikleyici (trigger)</strong> oluşturulmuş; ardından bu veritabanı <strong>C# Windows Forms</strong> arayüzüne <code>Npgsql</code> sürücüsü üzerinden bağlanmıştır.
</p>

<h3>2. Projenin Kapsamı ve Sistem Mimarisi</h3>
<ul>
  <li><strong>Daire &amp; Aidat Yönetimi:</strong> Site içerisindeki blok, daire ve dönemlik aidat kayıtlarının takibi ile ödenmemiş borçların anlık hesaplanması.</li>
  <li><strong>Oturan Yönetimi (Kalıtım):</strong> Üst varlık <code>Oturan</code> üzerinden <code>AileReisi</code> ve <code>Misafir</code> kayıtlarının saklı yordam ile yönetilmesi.</li>
  <li><strong>Mekan Yönetimi (Kalıtım):</strong> Üst varlık <code>Mekan</code> üzerinden <code>Havuz</code> (kapasite, derinlik) ve <code>Fitness</code> (alet sayısı, açıklama) alanlarının yönetilmesi.</li>
  <li><strong>Havuz ve Fitness Kullanım Takibi:</strong> Borç kontrolü yapılarak tesis kullanım kayıtlarının oluşturulması.</li>
  <li><strong>Ödeme ve Otomatik Loglama:</strong> Aidat ve hizmet ödemelerinin işlenmesi, ödenmemiş aidatların otomatik kapatılması ve <code>OdemeLog</code> tablosuna tetikleyici ile denetim kaydı düşülmesi.</li>
  <li><strong>Rezervasyon, Personel, Bakım ve Servis:</strong> Kapasite kontrollü havuz rezervasyonu, mekan bakımları ve personele atanan sakin servis talepleri.</li>
</ul>

<table class="data-table">
  <thead>
    <tr>
      <th>Katman / Bileşen</th>
      <th>Kullanılan Teknoloji</th>
      <th>Görevi</th>
    </tr>
  </thead>
  <tbody>
    <tr><td>Veritabanı Yönetim Sistemi</td><td>PostgreSQL 18 (PL/pgSQL)</td><td>16 tablo, PK/FK kısıtları, 4 fonksiyon ve 4 trigger</td></tr>
    <tr><td>Programlama Dili &amp; Arayüz</td><td>C# (.NET Framework 4.7.2) — Windows Forms</td><td>Arama, Ekleme, Güncelleme, Silme (CRUD) modülleri</td></tr>
    <tr><td>Veri Erişim Sürücüsü</td><td>Npgsql (ADO.NET)</td><td>Parametreli SQL ve saklı yordam çağrıları</td></tr>
    <tr><td>Modelleme &amp; Geliştirme</td><td>draw.io / Crow's Foot ER &amp; Visual Studio 2022</td><td>Varlık bağıntı tasarımı ve yazılım geliştirme</td></tr>
  </tbody>
</table>

<h3>3. İş Kuralları</h3>
<ol>
  <li>Bir tatil sitesinde birden fazla <strong>Daire</strong> bulunur; aynı blokta aynı daire numarası tekrar edemez (<code>UNIQUE (Blok, No)</code>).</li>
  <li>Her daireye dönemlik birden fazla <strong>Aidat</strong> borcu tanımlanabilir; bir aidat kaydı yalnızca bir daireye aittir (<code>1:N</code>).</li>
  <li>Bir dairede birden fazla <strong>Oturan</strong> kalabilir; her oturan bir daireye bağlıdır (<code>1:N</code>).</li>
  <li><strong>Oturan</strong> üst varlığından <strong>AileReisi</strong> ve <strong>Misafir</strong> alt varlıkları <strong>genelleme/kalıtım (IS-A)</strong> ile türetilmiştir. Alt tablolarda <code>OturanID</code> hem birincil anahtar (PK) hem yabancı anahtardır (FK) (<code>1:1</code>).</li>
  <li><strong>Mekan</strong> üst varlığından <strong>Havuz</strong> ve <strong>Fitness</strong> alt varlıkları <strong>genelleme/kalıtım (IS-A)</strong> ile türetilmiştir. Alt tablolarda <code>MekanID</code> hem PK hem FK olarak tanımlanır (<code>1:1</code>).</li>
  <li>Bir <strong>AileReisi</strong> havuz veya fitness kullanmak istediğinde dairenin ödenmemiş aidat borcu <code>fn_hesap_aidat</code> fonksiyonuyla kontrol edilir; borç varsa kullanım durumu <em>"Borç Nedeniyle Kullandırılmadı"</em> olarak kaydedilir. Misafirler tesisleri kullanabilir.</li>
  <li>Bir oturan birden fazla <strong>Ödeme</strong> yapabilir (<code>1:N</code>). Ödeme tipi <code>'Aidat'</code> ise ilgili dairenin ödenmemiş aidatları <code>fn_odeme_yap</code> fonksiyonuyla otomatik kapatılır ve her ödeme <code>trg_after_odeme_insert</code> tetikleyicisi ile <code>OdemeLog</code> tablosuna kaydedilir.</li>
  <li>Ödenmemiş aidat borcu bulunan bir daireye bağlı oturanın silinmesi <code>trg_before_oturan_delete</code> tetikleyicisi tarafından engellenir.</li>
  <li>Havuz mekanına yapılan her <strong>Rezervasyon</strong> kaydında <code>trg_after_rezervasyon_insert</code> tetikleyicisi havuz kapasitesini denetler; kapasite aşılırsa durum <code>'Reddedildi'</code>, uygunsa <code>'Onaylandı'</code> yapılır.</li>
  <li><code>Aidat</code> tablosunda ekleme, güncelleme veya silme gerçekleştiğinde <code>trg_after_aidat_change</code> tetikleyicisi ilgili dairedeki <code>AileReisi.Borc</code> alanını otomatik günceller.</li>
  <li>Her mekan için birden fazla <strong>Bakım</strong> kaydı (<code>1:N</code>), her <strong>Personel</strong> ve <strong>Oturan</strong> için birden fazla <strong>Servis</strong> kaydı (<code>1:N</code>) tutulabilir.</li>
</ol>

<!-- ==================== BÖLÜM b) ==================== -->
<div class="page-break"></div>
<h2 class="section">b) Varlık Bağıntı Modeli (Crow's Foot, Kalıtım) ve İlişkisel Şema</h2>

<h3>1. Varlık Bağıntı (ER) Diyagramı — Crow's Foot ve Kalıtım</h3>
<p>
  Aşağıdaki Crow's Foot Varlık Bağıntı Diyagramı sistemdeki <strong>16 tabloyu</strong>, birincil/yabancı anahtar yapılarını, kardinaliteleri (<code>1:N</code>, <code>1:1</code>) ve iki adet <strong>IS-A Genelleme/Kalıtım</strong> hiyerarşisini (<code>Oturan → AileReisi, Misafir</code> ve <code>Mekan → Fitness, Havuz</code>) göstermektedir.
</p>

<div style="margin: 10px 0 14px 0;">
  {er_svg}
</div>

<h3>2. İlişkisel Şema (Metinsel Gösterim — 16 Tablo)</h3>
<p>
  Aşağıdaki metinsel gösterimde <span class="pk">altı çizili kalın alanlar</span> birincil anahtarı (PK), <span class="fk">italik mavi alanlar</span> yabancı anahtarı (FK) ifade etmektedir:
</p>
<ol class="schema-list">
  <li><strong>Daire</strong> (<span class="pk">DaireID</span>, Blok, No, Kat)</li>
  <li><strong>Aidat</strong> (<span class="pk">AidatID</span>, <span class="fk">DaireID → Daire.DaireID</span>, Donem, Tutar, OdenmeDurumu, OdenmeTarihi)</li>
  <li><strong>Oturan</strong> (<span class="pk">OturanID</span>, Ad, Soyad, Telefon, Tip, <span class="fk">DaireID → Daire.DaireID</span>)</li>
  <li><strong>AileReisi</strong> (<span class="pk fk">OturanID → Oturan.OturanID</span>, AileNo, Borc) <em>[Oturan'dan Kalıtım — 1:1]</em></li>
  <li><strong>Misafir</strong> (<span class="pk fk">OturanID → Oturan.OturanID</span>, GelisTarihi, GidisTarihi) <em>[Oturan'dan Kalıtım — 1:1]</em></li>
  <li><strong>Mekan</strong> (<span class="pk">MekanID</span>, Ad, Tip)</li>
  <li><strong>Fitness</strong> (<span class="pk fk">MekanID → Mekan.MekanID</span>, Aciklama, AletSayisi) <em>[Mekan'dan Kalıtım — 1:1]</em></li>
  <li><strong>Havuz</strong> (<span class="pk fk">MekanID → Mekan.MekanID</span>, Kapasite, DerinlikCm) <em>[Mekan'dan Kalıtım — 1:1]</em></li>
  <li><strong>FitnessKullanim</strong> (<span class="pk">KullanimID</span>, <span class="fk">MekanID → Fitness.MekanID</span>, <span class="fk">OturanID → Oturan.OturanID</span>, Tarih, SureDakika, Durum)</li>
  <li><strong>HavuzKullanim</strong> (<span class="pk">KullanimID</span>, <span class="fk">MekanID → Havuz.MekanID</span>, <span class="fk">OturanID → Oturan.OturanID</span>, Tarih, SureDakika, Durum)</li>
  <li><strong>Odeme</strong> (<span class="pk">OdemeID</span>, <span class="fk">OturanID → Oturan.OturanID</span>, Tutar, Tarih, Tip)</li>
  <li><strong>OdemeLog</strong> (<span class="pk">LogID</span>, OdemeID, OturanID, Tutar, Tarih, Aciklama) <em>[Denetim / Log Tablosu]</em></li>
  <li><strong>Rezervasyon</strong> (<span class="pk">RezervasyonID</span>, <span class="fk">OturanID → Oturan.OturanID</span>, <span class="fk">MekanID → Mekan.MekanID</span>, Baslangic, Bitis, KisiSayisi, Durum)</li>
  <li><strong>Personel</strong> (<span class="pk">PersonelID</span>, Ad, Soyad, Gorev)</li>
  <li><strong>Bakim</strong> (<span class="pk">BakimID</span>, <span class="fk">MekanID → Mekan.MekanID</span>, Aciklama, Baslangic, Bitis)</li>
  <li><strong>Servis</strong> (<span class="pk">ServisID</span>, <span class="fk">OturanID → Oturan.OturanID</span>, <span class="fk">PersonelID → Personel.PersonelID</span>, Tarih, Aciklama)</li>
</ol>

<!-- ==================== BÖLÜM c) ==================== -->
<div class="page-break"></div>
<h2 class="section">c) Veritabanını İçerisindeki Verilerle Birlikte Oluşturan SQL İfadeleri</h2>
<p>
  Aşağıdaki PostgreSQL scripti (<code>tatil_sitesi_db.sql</code>), 16 tabloyu, iki kalıtım yapısını, 4 saklı yordamı, 4 tetikleyiciyi ve tüm tablolar için başlangıç örnek verilerini tek seferde oluşturmaktadır:
</p>
<pre class="code-block">{highlight_sql(full_sql)}</pre>

<!-- ==================== BÖLÜM d) ==================== -->
<div class="page-break"></div>
<h2 class="section">d) Saklı Yordamlar / Fonksiyonlar (4 Adet) ve Tetikleyiciler (4 Adet)</h2>

<h3>1. Saklı Yordamlar / Fonksiyonlar (Tetikleyiciler Hariç — Uygulamada Kullanılanlar)</h3>

<div class="item-card">
  <h4>1. fn_ekle_oturan(p_ad, p_soyad, p_telefon, p_tip, p_daireid, p_aileno, p_kalmagun)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> Üst varlık tablosu olan <code>Oturan</code> tablosuna yeni site sakinini ekler ve seçilen tipe göre kalıtım alt tablosuna (<code>AileReisi</code> için aile numarası ve güncel borç; <code>Misafir</code> için geliş ve gidiş tarihi) otomatik kayıt açarak oluşan <code>OturanID</code> değerini döndürür.<br/>
    <strong>Uygulamada Kullanımı:</strong> <code>OturanForm</code> ekranındaki <em>"Ekle (fn_ekle_oturan)"</em> butonunda doğrudan çağrılır.
  </p>
</div>

<div class="item-card">
  <h4>2. fn_hesap_aidat(p_daireid)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> Parametre olarak verilen dairenin <code>Aidat</code> tablosundaki ödenmemiş (<code>OdenmeDurumu = FALSE</code>) kayıtlarının toplam tutarını hesaplayıp <code>NUMERIC</code> olarak döndürür; ödenmemiş borç yoksa <code>0</code> verir.<br/>
    <strong>Uygulamada Kullanımı:</strong> <code>HavuzForm</code> ve <code>FitnessForm</code> ekranlarındaki <em>"Borç Kontrolü (fn_hesap_aidat)"</em> butonlarında ve <code>DaireAidatForm</code> listeleme sorgusunda kullanılır.
  </p>
</div>

<div class="item-card">
  <h4>3. fn_ekle_kullanim(p_mekanid, p_oturanid, p_sure)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> Kullanıcının tipini ve daire borcunu (<code>fn_hesap_aidat</code> aracılığıyla) kontrol eder. Aile reisinin borcu varsa durumu <em>"Borç Nedeniyle Kullandırılmadı"</em>, borcu yoksa <em>"Kullandırıldı"</em>, misafir ise <em>"Kullandırıldı (Misafir)"</em> olarak belirleyip mekanın türüne göre <code>HavuzKullanim</code> veya <code>FitnessKullanim</code> tablosuna ekler.<br/>
    <strong>Uygulamada Kullanımı:</strong> <code>HavuzForm</code> ve <code>FitnessForm</code> ekranlarındaki <em>"Ekle (fn_ekle_kullanim)"</em> butonlarında çağrılır.
  </p>
</div>

<div class="item-card">
  <h4>4. fn_odeme_yap(p_oturanid, p_tutar, p_tip)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> <code>Odeme</code> tablosuna yeni ödeme kaydı ekler. Ödeme tipi <code>'Aidat'</code> ise ödemeyi yapan oturanın bağlı olduğu dairenin tüm ödenmemiş aidatlarını ödendi (<code>OdenmeDurumu = TRUE</code>) durumuna getirir ve ödeme ID'sini döndürür.<br/>
    <strong>Uygulamada Kullanımı:</strong> <code>OdemeForm</code> ekranındaki <em>"Ödeme Yap (fn_odeme_yap)"</em> butonunda çağrılır.
  </p>
</div>

<h3>2. Tetikleyiciler (Trigger — 4 Adet)</h3>

<div class="item-card trg">
  <h4>1. trg_after_odeme_insert (AFTER INSERT ON Odeme)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> <code>Odeme</code> tablosuna her yeni ödeme eklendiğinde otomatik devreye girer ve muhasebe/denetim izi oluşturmak amacıyla ödeme bilgilerini <code>OdemeLog</code> tablosuna kaydeder.
  </p>
</div>

<div class="item-card trg">
  <h4>2. trg_before_oturan_delete (BEFORE DELETE ON Oturan)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> Bir oturan kaydı silinmek istendiğinde bağlı olduğu dairenin ödenmemiş aidat borcunu <code>fn_hesap_aidat</code> ile kontrol eder; borç sıfırdan büyükse <code>RAISE EXCEPTION</code> fırlatarak silme işlemini engeller ve C# arayüzünde kullanıcıya uyarı gösterir.
  </p>
</div>

<div class="item-card trg">
  <h4>3. trg_after_rezervasyon_insert (AFTER INSERT ON Rezervasyon)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> Bir havuza yeni rezervasyon eklendiğinde mevcut onaylı rezervasyonlardaki toplam kişi sayısı ile <code>Havuz.Kapasite</code> değerini karşılaştırır; kapasite aşılırsa rezervasyon durumunu otomatik <code>'Reddedildi'</code>, uygunsa <code>'Onaylandı'</code> olarak günceller.
  </p>
</div>

<div class="item-card trg">
  <h4>4. trg_after_aidat_change (AFTER INSERT OR UPDATE OR DELETE ON Aidat)</h4>
  <p style="margin:0;">
    <strong>İşlevi:</strong> <code>Aidat</code> tablosunda herhangi bir ekleme, güncelleme (örneğin ödeme ile kapanma) veya silme işlemi yapıldığında ilgili dairedeki <code>AileReisi.Borc</code> alanını <code>fn_hesap_aidat</code> ile yeniden hesaplayarak otomatik senkronize tutar.
  </p>
</div>

<!-- ==================== BÖLÜM e) ==================== -->
<div class="page-break"></div>
<h2 class="section">e) Arama, Ekleme, Silme ve Güncelleme İşlemlerine Ait Ekran Görüntüleri</h2>
<p>
  Geliştirilen C# Windows Forms uygulamasında tüm modüller (<em>Daire &amp; Aidat Yönetimi, Mekan Yönetimi, Oturan Yönetimi, Ödeme Yönetimi, Havuz Kullanımı, Fitness Kullanımı</em>) doğrudan PostgreSQL veritabanı ile çalışmakta olup her ekranda <strong>Arama</strong>, <strong>Ekleme</strong>, <strong>Güncelleme</strong> ve <strong>Silme</strong> işlevleri eksiksiz desteklenmektedir.
</p>

{screenshot_slot("1_anamenu.png", "1. Ana Menü Ekranı (Form1)", "Şekil 1: Tatil Sitesi Yönetim Sistemi ana menü arayüzü — tüm veritabanı modüllerine erişim butonları.")}
{screenshot_slot("2_arama.png", "2. Arama İşlemi (PostgreSQL ILIKE Sorgusu)", "Şekil 2: Oturan veya Mekan Yönetimi ekranında arama kutusu kullanılarak veritabanından kayıt filtreleme.")}
{screenshot_slot("3_ekleme.png", "3. Ekleme İşlemi (Saklı Yordam Çağrısı)", "Şekil 3: Oturan Yönetimi (fn_ekle_oturan) veya Ödeme Yönetimi (fn_odeme_yap) üzerinden yeni kayıt ekleme ve onay mesajı.")}
{screenshot_slot("4_guncelleme.png", "4. Güncelleme İşlemi (UPDATE)", "Şekil 4: DataGridView üzerinden seçilen kaydın düzenlenip PostgreSQL üzerinde güncellenmesi.")}
{screenshot_slot("5_silme.png", "5. Silme İşlemi ve Tetikleyici (Trigger) Kontrolü", "Şekil 5: Kayıt silme işlemi ve ödenmemiş borç bulunduğunda trg_before_oturan_delete tetikleyicisinin silmeyi engelleme uyarısı.")}

<!-- ==================== BÖLÜM f) ==================== -->
<div class="page-break"></div>
<h2 class="section">f) Uygulamanın Kaynak Kodları</h2>
<p>
  Uygulamanın tüm kaynak kodları (C# Windows Forms dosyaları, veritabanı bağlantı katmanı, PostgreSQL kurulum scripti ve ER diyagramı) aşağıdaki GitHub deposunda paylaşılmaktadır:
</p>
<div class="note-box">
  <strong>GitHub Kaynak Kod Deposu:</strong> https://github.com/AliElhuseyin/TatilSitesi.git
</div>

<h3>1. PostgreSQL Bağlantı ve Veri Erişim Sınıfı (Veritabani.cs)</h3>
<pre class="code-block">{highlight_csharp(cs_veritabani)}</pre>

<h3>2. Saklı Yordamların Uygulama İçerisinde Kullanımı</h3>
<pre class="code-block">{highlight_csharp(cs_fonksiyon_cagrilari)}</pre>

<h3>Genel Değerlendirme ve Sonuç</h3>
<p>
  Geliştirilen <strong>Tatil Sitesi Yönetim Sistemi</strong>, PostgreSQL üzerinde Database-First yaklaşımıyla oluşturulan 16 tabloluk normalleştirilmiş veritabanı, iki farklı kalıtım yapısı, uygulama içinden aktif olarak çağrılan 4 saklı yordam ve veri bütünlüğünü garanti altına alan 4 tetikleyici ile BSM 211 proje gereksinimlerini eksiksiz karşılamaktadır.
</p>

</body>
</html>
'''

html_path = os.path.join(RAPOR_DIR, "Rapor.html")
pdf_path = os.path.join(RAPOR_DIR, "Rapor.pdf")
with open(html_path, "w", encoding="utf-8") as f:
    f.write(html_doc)

chrome = r"C:\Program Files\Google\Chrome\Application\chrome.exe"
subprocess.run([
    chrome,
    "--headless=new",
    "--disable-gpu",
    "--no-sandbox",
    "--no-pdf-header-footer",
    f"--print-to-pdf={pdf_path}",
    "file:///" + html_path.replace("\\", "/")
], check=True)

print("HTML:", html_path)
print("PDF :", pdf_path, os.path.getsize(pdf_path), "bytes")

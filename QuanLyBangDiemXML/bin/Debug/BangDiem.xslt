<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

	<xsl:output method="html" encoding="UTF-8" indent="yes" omit-xml-declaration="yes"/>
	<xsl:decimal-format name="vn" decimal-separator="." grouping-separator=","/>

	<xsl:param name="NgayIn"/>

	<xsl:variable name="tong"     select="count(BangDiem/SinhVien)"/>
	<xsl:variable name="sum_tb"   select="sum(BangDiem/SinhVien/DiemTB)"/>
	<xsl:variable name="cnt_tb"   select="count(BangDiem/SinhVien[normalize-space(DiemTB)!=''])"/>

	<xsl:variable name="tb_chung">
		<xsl:choose>
			<xsl:when test="$cnt_tb > 0">
				<xsl:value-of select="$sum_tb div $cnt_tb"/>
			</xsl:when>
			<xsl:otherwise>0</xsl:otherwise>
		</xsl:choose>
	</xsl:variable>

	<xsl:variable name="gioi" select="count(BangDiem/SinhVien[XepLoai='Giỏi' or XepLoai='Xuất sắc'])"/>
	<xsl:variable name="kha"  select="count(BangDiem/SinhVien[XepLoai='Khá'])"/>
	<xsl:variable name="tb"   select="count(BangDiem/SinhVien[XepLoai='Trung bình'])"/>
	<xsl:variable name="yeu"  select="$tong - ($gioi + $kha + $tb)"/>

	<xsl:template match="/">
		<html lang="vi">
			<head>
				<meta charset="UTF-8"/>
				<title>Báo Cáo Điểm Sinh Viên</title>
				<style>
					/* (Giữ nguyên phần CSS đẹp ở bước trước của bạn) */
					:root { --primary: #0056b3; --text: #333; --light: #f8f9fa; --border: #dee2e6; --success: #28a745; --info: #17a2b8; --warning: #ffc107; --danger: #dc3545; }
					* { box-sizing: border-box; }
					body { font-family: 'Segoe UI', Arial, sans-serif; background: #e9ecef; margin: 0; padding: 20px; color: var(--text); line-height: 1.5; }
					.paper { background: white; width: 210mm; min-height: 297mm; margin: 0 auto; padding: 20mm; box-shadow: 0 5px 15px rgba(0,0,0,0.1); position: relative; }
					.header { border-bottom: 2px solid var(--primary); padding-bottom: 15px; margin-bottom: 25px; display: flex; justify-content: space-between; align-items: flex-end; }
					.brand { font-size: 14px; font-weight: bold; color: #666; text-transform: uppercase; }
					.date { font-size: 12px; font-style: italic; color: #888; }
					h1 { text-align: center; color: var(--primary); text-transform: uppercase; font-size: 24px; margin: 20px 0; letter-spacing: 1px; }
					.stats { display: flex; gap: 15px; margin-bottom: 20px; flex-wrap: wrap; background: var(--light); padding: 10px 15px; border-radius: 6px; border: 1px solid var(--border); }
					.stat-item { font-size: 13px; }
					.stat-item b { color: var(--primary); margin-right: 5px; }
					table { width: 100%; border-collapse: collapse; margin-bottom: 30px; font-size: 13px; }
					th { background: var(--primary); color: white; padding: 10px; text-align: left; font-weight: 600; border: 1px solid #004494; }
					td { border: 1px solid var(--border); padding: 8px 10px; vertical-align: middle; }
					tr:nth-child(even) { background-color: #f8f9fa; }
					tr:hover { background-color: #e2e6ea; }
					.badge { display: inline-block; padding: 4px 8px; border-radius: 4px; font-size: 11px; font-weight: bold; color: white; min-width: 70px; text-align: center; }
					.bg-gioi { background-color: var(--success); } .bg-kha { background-color: var(--info); } .bg-tb { background-color: var(--warning); color: #333; } .bg-yeu { background-color: var(--danger); }
					.footer { display: flex; justify-content: space-between; margin-top: 50px; }
					.sign-box { text-align: center; width: 40%; }
					.sign-title { font-weight: bold; margin-bottom: 80px; }
					.sign-note { font-style: italic; font-size: 12px; color: #666; }
					.center { text-align: center; } .right { text-align: right; } .bold { font-weight: 600; } .mono { font-family: 'Consolas', monospace; letter-spacing: -0.5px; }
					@media print { body { background: none; padding: 0; } .paper { box-shadow: none; margin: 0; width: 100%; padding: 10mm; } thead { display: table-header-group; } tr { page-break-inside: avoid; } .stats, .header { -webkit-print-color-adjust: exact; } }
				</style>
			</head>
			<body>
				<div class="paper">
					<div class="header">
						<div class="brand">Trường ĐH Sư Phạm Kỹ Thuật</div>

						<div class="date">
							Ngày xuất báo cáo: <xsl:value-of select="$NgayIn"/>
						</div>

					</div>

					<h1>Danh Sách Bảng Điểm Sinh Viên</h1>

					<div class="stats">
						<div class="stat-item">
							<b>Tổng số:</b> <xsl:value-of select="$tong"/> SV
						</div>
						<div class="stat-item">
							<b>TB Chung:</b>
							<span class="mono">
								<xsl:value-of select="format-number($tb_chung, '0.00')"/>
							</span>
						</div>
						<div class="stat-item">
							| <b>Giỏi:</b> <xsl:value-of select="$gioi"/>
						</div>
						<div class="stat-item">
							<b>Khá:</b>
							<xsl:value-of select="$kha"/>
						</div>
						<div class="stat-item">
							<b>TB:</b>
							<xsl:value-of select="$tb"/>
						</div>
						<div class="stat-item">
							<b>Khác:</b>
							<xsl:value-of select="$yeu"/>
						</div>
					</div>

					<table>
						<thead>
							<tr>
								<th class="center" width="5%">STT</th>
								<th width="15%">Mã SV</th>
								<th width="25%">Họ và Tên</th>
								<th class="center" width="10%">Lớp</th>
								<th width="20%">Môn Học</th>
								<th class="center" width="10%">Điểm TB</th>
								<th class="center" width="15%">Xếp Loại</th>
							</tr>
						</thead>
						<tbody>
							<xsl:for-each select="BangDiem/SinhVien">
								<tr>
									<td class="center">
										<xsl:value-of select="position()"/>
									</td>
									<td class="bold mono">
										<xsl:value-of select="MaSV"/>
									</td>
									<td style="text-transform: capitalize;">
										<xsl:value-of select="HoTen"/>
									</td>
									<td class="center">
										<xsl:value-of select="Lop"/>
									</td>
									<td>
										<xsl:value-of select="MonHoc"/>
									</td>
									<td class="center bold mono" style="color: #0056b3;">
										<xsl:value-of select="format-number(DiemTB, '0.00')"/>
									</td>
									<td class="center">
										<xsl:choose>
											<xsl:when test="XepLoai='Giỏi' or XepLoai='Xuất sắc'">
												<span class="badge bg-gioi">
													<xsl:value-of select="XepLoai"/>
												</span>
											</xsl:when>
											<xsl:when test="XepLoai='Khá'">
												<span class="badge bg-kha">
													<xsl:value-of select="XepLoai"/>
												</span>
											</xsl:when>
											<xsl:when test="XepLoai='Trung bình'">
												<span class="badge bg-tb">TB</span>
											</xsl:when>
											<xsl:otherwise>
												<span class="badge bg-yeu">
													<xsl:value-of select="XepLoai"/>
												</span>
											</xsl:otherwise>
										</xsl:choose>
									</td>
								</tr>
							</xsl:for-each>
						</tbody>
					</table>

					<div class="footer">
						<div class="sign-box">
							<div class="sign-title">NGƯỜI LẬP BIỂU</div>
							<div class="sign-note">(Ký và ghi rõ họ tên)</div>
						</div>
						<div class="sign-box">
							<div class="sign-title">XÁC NHẬN CỦA KHOA</div>
							<div class="sign-note">(Ký và đóng dấu)</div>
						</div>
					</div>
				</div>
			</body>
		</html>
	</xsl:template>
</xsl:stylesheet>
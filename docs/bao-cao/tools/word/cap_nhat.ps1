# Mo mot phien Word rieng, cap nhat muc luc, danh muc va moi truong, luu, xuat PDF, dem trang.
# Chi mo dung tep duoc truyen vao; khong dung toi Word ma nguoi dung dang mo.
param([Parameter(Mandatory = $true)][string]$Docx)
$ErrorActionPreference = 'Stop'
$Docx = (Resolve-Path -LiteralPath $Docx).Path
$pdf = [IO.Path]::ChangeExtension($Docx, '.pdf')
$khoa = Join-Path (Split-Path $Docx) ('~$' + (Split-Path $Docx -Leaf).Substring(2))
if (Test-Path -LiteralPath $khoa) { throw "Tep dang mo trong Word: $Docx" }
$word = New-Object -ComObject Word.Application
$doc = $null
try {
    $word.Visible = $false
    $word.DisplayAlerts = 0
    $word.AutomationSecurity = 3
    $doc = $word.Documents.Open($Docx, $false, $false, $false)
    for ($i = 0; $i -lt 2; $i++) {
        [void]$doc.Fields.Update()
        foreach ($t in $doc.TablesOfContents) { $t.Update() }
        foreach ($t in $doc.TablesOfFigures) { $t.Update() }
        $doc.Repaginate()
    }
    $trang = @{}
    foreach ($b in 'BM_MoDau', 'BM_PhuLuc') { $trang[$b] = $doc.Bookmarks.Item($b).Range.Information(3) }
    $doc.Save()
    $doc.ExportAsFixedFormat($pdf, 17)
    $kq = [ordered]@{
        tong = $doc.ComputeStatistics(2); mo_dau = $trang['BM_MoDau']; phu_luc = $trang['BM_PhuLuc']
        than_bai = $trang['BM_PhuLuc'] - $trang['BM_MoDau']
    }
    $kq | ConvertTo-Json -Compress
}
finally {
    if ($doc) { $doc.Close([ref]0) }
    $word.Quit([ref]0)
    if ($doc) { [void][Runtime.InteropServices.Marshal]::ReleaseComObject($doc) }
    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($word)
    [GC]::Collect(); [GC]::WaitForPendingFinalizers()
}

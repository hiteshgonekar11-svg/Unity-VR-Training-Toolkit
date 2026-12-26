Add-Type -AssemblyName System.Drawing
$dir="$PWD\Samples~\Sorting\Resources\GonekarSorting"
New-Item -ItemType Directory -Force $dir | Out-Null
function Write-LabelTexture($name,$value,$w=250,$h=72,$size=31){
 $b=[System.Drawing.Bitmap]::new($w*2,$h*2)
 $g=[System.Drawing.Graphics]::FromImage($b)
 $g.SmoothingMode='AntiAlias'
 $g.TextRenderingHint='AntiAliasGridFit'
 if ($name -eq 'circle') {$g.FillEllipse([System.Drawing.Brushes]::DarkOrange,2,2,260,260)}
 elseif ($name -eq 'square') {$g.Clear([System.Drawing.Color]::DodgerBlue)}
 else {
 $f=[System.Drawing.Font]::new('Nirmala UI',$size*2,[System.Drawing.GraphicsUnit]::Pixel)
 $measure=$g.MeasureString($value,$f)
 if($measure.Width -gt $w*2){throw $value}
 $g.DrawString($value,$f,[System.Drawing.Brushes]::White,[single]($w-$measure.Width/2),[single]($h-$measure.Height/2))
 $f.Dispose()
 }
 $b.Save("$dir\$name.png",[System.Drawing.Imaging.ImageFormat]::Png)
 $g.Dispose();$b.Dispose()
}
$j=Get-Content Samples~/Sorting/Sorting.json -Raw -Encoding utf8 | ConvertFrom-Json
for($i=0;$i -lt $j.steps.Count;$i++){
 $s=$j.steps[$i]
 Write-LabelTexture "step$i" $s.hi 940 86 36
 for($k=0;$k -lt $s.answersHi.Count;$k++){Write-LabelTexture "q${i}_$k" $s.answersHi[$k]}
}
Write-LabelTexture done "अभ्यास पूरा हुआ" 940 86 36
Write-LabelTexture restart "फिर शुरू करें"
Write-LabelTexture back "पीछे"
Write-LabelTexture next "आगे"
Write-LabelTexture finish "समाप्त करें"
Write-LabelTexture ok "सही जवाब"
Write-LabelTexture retry "फिर कोशिश करें"
Write-LabelTexture circle '' 132 132
Write-LabelTexture square '' 132 132


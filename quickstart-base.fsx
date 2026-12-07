(**

*)
#r "nuget: RProvider,{{package-version}}"
(**
# Quickstart: Using Statistical Packages

A strong R community has contributed over 20,000 packages to CRAN,
R's central package registry. The F# R Type Provider enables you to
use every single one of them from within the F# environment.

Using RRrovider, you can orchestrate R workflows and manipulate R data,
pass in F# values, and extract R values back to F#.

For this example, we simply demonstrate some basic RProvider concepts
using the built-in `stats` package.

## Example: Linear Regression

Let's perform a simple linear regression from the F# interactive,
using the R.lm function.

Once you have referenced RProvider's nuget package in your script,
library, or app, you can reference the required libraries and packages this way:

*)
open RProvider
open RProvider.Operators

open RProvider.graphics
open RProvider.stats
(**
Once the libraries and packages have been loaded,
Imagine that our true model is

Y = 5.0 + 3.0 * X1 - 2.0 * X2 + noise

Let's generate a fake dataset using F# that follows this model:

*)
// Random number generator
let rng = System.Random()
let rand () = rng.NextDouble()

// Generate fake X1 and X2 
let X1s = [ for i in 0 .. 9 -> 10. * rand () ]
let X2s = [ for i in 0 .. 9 -> 5. * rand () ]

// Build Ys, following the "true" model
let Ys = [ for i in 0 .. 9 -> 5. + 3. * X1s.[i] - 2. * X2s.[i] + rand () ]
(**
Using linear regression on this dataset, we should be able to
estimate the coefficients 5.0, 3.0 and -2.0, with some imprecision
due to the "noise" part.

Let's first put our dataset into a R dataframe; this allows us
to name our vectors, and use these names in R formulas afterwards:

*)
let dataset = [ 
    "Y" => Ys
    "X1" => X1s
    "X2" => X2s ] |> R.data_frame
(**
We can now use R to perform a linear regression.
We call the [R.lm function](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/lm.html),
passing it the formula we want to estimate.
(See the [R manual on formulas](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/formula.html)
for more on their somewhat esoteric construction)

*)
let result = R.lm(formula = "Y~X1+X2", data = dataset)
(**
## Extracting Results from R to F#

The result we get back from R is a R Expression.
The R Type Provider tries as much as possible to keep data
as R Expressions, rather than converting back-and-forth
between F# and R types. It limits translations
between the 2 languages, which has performance benefits,
and simplifies composing R operations. On the other hand,
we need to extract the results from the R expression
into F# types.

The [R docs for lm](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/lm.html)
describes what R.lm returns: a R List. We can now retrieve each element,
accessing it by name (as defined in the documentation).
For instance, let's retrieve the coefficients and residuals,
which are both R vectors containg floats:

*)
let coefficients = result?coefficients.AsVector().AsReal()
let residuals = result?residuals.AsVector().AsReal()
(**
We can also produce summary statistics about our model,
like R^2, which measures goodness-of-fit - close to 0
indicates a very poor fit, and close to 1 a good fit.
See [R docs for the details on Summary](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/summary.lm.html).

*)
let summary = R.summary result

summary?``r.squared``.AsScalar()(* output: 
NumericS
  { Sexp = { Ptr = RBridge.RSafeHandle
           EngineId = 53127871-a737-4295-a022-19b2db279f90 } }*)
(**
Finally, we can directly pass results, which is a R expression,
to R.plot, to produce some fancy charts describing our model:

*)
Graphics.svg 8 4 (fun _ -> R.plot result)(* output: 
<?xml version='1.0' encoding='UTF-8' ?>
<svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='576.00pt' height='288.00pt' viewBox='0 0 576.00 288.00'>
<g class='svglite'>
<defs>
  <style type='text/css'><![CDATA[
    .svglite line, .svglite polyline, .svglite polygon, .svglite path, .svglite rect, .svglite circle {
      fill: none;
      stroke: #000000;
      stroke-linecap: round;
      stroke-linejoin: round;
      stroke-miterlimit: 10.00;
    }
    .svglite text {
      white-space: pre;
    }
    .svglite g.glyphgroup path {
      fill: inherit;
      stroke: none;
    }
  ]]></style>
</defs>
<rect width='100%' height='100%' style='stroke: none; fill: #FFFFFF;'/>
<defs>
  <clipPath id='cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA='>
    <rect x='0.00' y='0.00' width='576.00' height='288.00' />
  </clipPath>
</defs>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
</g>
<defs>
  <clipPath id='cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng=='>
    <rect x='59.04' y='59.04' width='486.72' height='155.52' />
  </clipPath>
</defs>
<g clip-path='url(#cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng==)'>
</g>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
<line x1='77.07' y1='214.56' x2='494.91' y2='214.56' style='stroke-width: 0.75;' />
<line x1='77.07' y1='214.56' x2='77.07' y2='221.76' style='stroke-width: 0.75;' />
<line x1='146.71' y1='214.56' x2='146.71' y2='221.76' style='stroke-width: 0.75;' />
<line x1='216.35' y1='214.56' x2='216.35' y2='221.76' style='stroke-width: 0.75;' />
<line x1='285.99' y1='214.56' x2='285.99' y2='221.76' style='stroke-width: 0.75;' />
<line x1='355.63' y1='214.56' x2='355.63' y2='221.76' style='stroke-width: 0.75;' />
<line x1='425.27' y1='214.56' x2='425.27' y2='221.76' style='stroke-width: 0.75;' />
<line x1='494.91' y1='214.56' x2='494.91' y2='221.76' style='stroke-width: 0.75;' />
<text x='77.07' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.0</text>
<text x='146.71' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.1</text>
<text x='216.35' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.2</text>
<text x='285.99' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.3</text>
<text x='355.63' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.4</text>
<text x='425.27' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<text x='494.91' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.6</text>
<line x1='59.04' y1='188.84' x2='59.04' y2='69.77' style='stroke-width: 0.75;' />
<line x1='59.04' y1='188.84' x2='51.84' y2='188.84' style='stroke-width: 0.75;' />
<line x1='59.04' y1='149.15' x2='51.84' y2='149.15' style='stroke-width: 0.75;' />
<line x1='59.04' y1='109.46' x2='51.84' y2='109.46' style='stroke-width: 0.75;' />
<line x1='59.04' y1='69.77' x2='51.84' y2='69.77' style='stroke-width: 0.75;' />
<text transform='translate(41.76,188.84) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='10.67px' lengthAdjust='spacingAndGlyphs'>-1</text>
<text transform='translate(41.76,149.15) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='6.67px' lengthAdjust='spacingAndGlyphs'>0</text>
<text transform='translate(41.76,109.46) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='6.67px' lengthAdjust='spacingAndGlyphs'>1</text>
<text transform='translate(41.76,69.77) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='6.67px' lengthAdjust='spacingAndGlyphs'>2</text>
<polygon points='59.04,214.56 545.76,214.56 545.76,59.04 59.04,59.04 ' style='stroke-width: 0.75;' />
<text x='302.40' y='269.28' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='50.03px' lengthAdjust='spacingAndGlyphs'>Leverage</text>
<text transform='translate(12.96,136.80) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='122.06px' lengthAdjust='spacingAndGlyphs'>Standardized residuals</text>
</g>
<g clip-path='url(#cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng==)'>
<circle cx='268.56' cy='191.16' r='2.70' style='stroke-width: 0.75;' />
<circle cx='262.64' cy='190.60' r='2.70' style='stroke-width: 0.75;' />
<circle cx='193.84' cy='151.84' r='2.70' style='stroke-width: 0.75;' />
<circle cx='154.13' cy='99.10' r='2.70' style='stroke-width: 0.75;' />
<circle cx='208.01' cy='149.21' r='2.70' style='stroke-width: 0.75;' />
<circle cx='348.68' cy='74.73' r='2.70' style='stroke-width: 0.75;' />
<circle cx='527.73' cy='193.00' r='2.70' style='stroke-width: 0.75;' />
<circle cx='210.21' cy='145.32' r='2.70' style='stroke-width: 0.75;' />
<circle cx='382.92' cy='198.87' r='2.70' style='stroke-width: 0.75;' />
<circle cx='303.15' cy='114.76' r='2.70' style='stroke-width: 0.75;' />
<polyline points='154.13,102.17 193.84,138.66 208.01,149.25 210.21,148.89 262.64,173.01 268.56,168.86 303.15,142.45 348.68,178.53 382.92,193.94 527.73,194.81 ' style='stroke-width: 0.75; stroke: #DF536B;' />
<line x1='59.04' y1='149.15' x2='545.76' y2='149.15' style='stroke-width: 0.75; stroke: #BEBEBE; stroke-dasharray: 1.00,3.00;' />
<line x1='77.07' y1='214.56' x2='77.07' y2='59.04' style='stroke-width: 0.75; stroke: #BEBEBE; stroke-dasharray: 1.00,3.00;' />
</g>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
<text x='302.40' y='283.68' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='403.58px' lengthAdjust='spacingAndGlyphs'>(function (formula, data, subset, weights, na.action, method = "qr", model  ...</text>
</g>
<g clip-path='url(#cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng==)'>
<polyline points='81.57,-453.16 86.22,-272.17 90.86,-192.85 95.50,-145.66 100.14,-113.44 104.78,-89.62 109.42,-71.06 114.07,-56.06 118.71,-43.60 123.35,-33.03 127.99,-23.91 132.63,-15.93 137.28,-8.86 141.92,-2.54 146.56,3.15 151.20,8.32 155.84,13.04 160.49,17.38 165.13,21.39 169.77,25.10 174.41,28.56 179.05,31.80 183.69,34.83 188.34,37.68 192.98,40.37 197.62,42.91 202.26,45.32 206.90,47.61 211.55,49.79 216.19,51.86 220.83,53.85 225.47,55.74 230.11,57.56 234.75,59.31 239.40,60.98 244.04,62.59 248.68,64.15 253.32,65.65 257.96,67.09 262.61,68.49 267.25,69.85 271.89,71.16 276.53,72.43 281.17,73.66 285.82,74.86 290.46,76.02 295.10,77.15 299.74,78.25 304.38,79.32 309.02,80.37 313.67,81.39 318.31,82.38 322.95,83.35 327.59,84.30 332.23,85.23 336.88,86.14 341.52,87.03 346.16,87.90 350.80,88.75 355.44,89.59 360.09,90.40 364.73,91.21 369.37,92.00 374.01,92.77 378.65,93.53 383.29,94.28 387.94,95.02 392.58,95.74 397.22,96.46 401.86,97.16 406.50,97.85 411.15,98.53 415.79,99.20 420.43,99.86 425.07,100.52 429.71,101.16 434.36,101.80 439.00,102.42 443.64,103.04 448.28,103.66 452.92,104.26 457.56,104.86 462.21,105.45 466.85,106.04 471.49,106.62 476.13,107.19 480.77,107.76 485.42,108.33 490.06,108.88 494.70,109.44 499.34,109.99 503.98,110.53 508.63,111.07 513.27,111.61 517.91,112.14 522.55,112.67 527.19,113.20 531.83,113.72 536.48,114.24 541.12,114.76 545.76,115.27 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,751.47 86.22,570.48 90.86,491.16 95.50,443.97 100.14,411.75 104.78,387.92 109.42,369.37 114.07,354.37 118.71,341.91 123.35,331.34 127.99,322.22 132.63,314.23 137.28,307.17 141.92,300.85 146.56,295.16 151.20,289.99 155.84,285.27 160.49,280.93 165.13,276.92 169.77,273.20 174.41,269.74 179.05,266.51 183.69,263.48 188.34,260.63 192.98,257.94 197.62,255.40 202.26,252.99 206.90,250.70 211.55,248.52 216.19,246.44 220.83,244.46 225.47,242.56 230.11,240.75 234.75,239.00 239.40,237.33 244.04,235.71 248.68,234.16 253.32,232.66 257.96,231.21 262.61,229.82 267.25,228.46 271.89,227.15 276.53,225.88 281.17,224.65 285.82,223.45 290.46,222.29 295.10,221.16 299.74,220.06 304.38,218.98 309.02,217.94 313.67,216.92 318.31,215.92 322.95,214.95 327.59,214.00 332.23,213.08 336.88,212.17 341.52,211.28 346.16,210.41 350.80,209.56 355.44,208.72 360.09,207.90 364.73,207.10 369.37,206.31 374.01,205.53 378.65,204.77 383.29,204.02 387.94,203.29 392.58,202.56 397.22,201.85 401.86,201.15 406.50,200.46 411.15,199.78 415.79,199.11 420.43,198.44 425.07,197.79 429.71,197.15 434.36,196.51 439.00,195.88 443.64,195.26 448.28,194.65 452.92,194.05 457.56,193.45 462.21,192.85 466.85,192.27 471.49,191.69 476.13,191.11 480.77,190.54 485.42,189.98 490.06,189.42 494.70,188.87 499.34,188.32 503.98,187.78 508.63,187.23 513.27,186.70 517.91,186.17 522.55,185.64 527.19,185.11 531.83,184.59 536.48,184.07 541.12,183.55 545.76,183.04 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,-702.65 86.22,-446.69 90.86,-334.51 95.50,-267.78 100.14,-222.21 104.78,-188.52 109.42,-162.27 114.07,-141.06 118.71,-123.45 123.35,-108.50 127.99,-95.59 132.63,-84.31 137.28,-74.31 141.92,-65.38 146.56,-57.33 151.20,-50.02 155.84,-43.34 160.49,-37.20 165.13,-31.53 169.77,-26.28 174.41,-21.39 179.05,-16.81 183.69,-12.53 188.34,-8.49 192.98,-4.69 197.62,-1.10 202.26,2.31 206.90,5.55 211.55,8.63 216.19,11.56 220.83,14.37 225.47,17.05 230.11,19.62 234.75,22.09 239.40,24.46 244.04,26.74 248.68,28.94 253.32,31.06 257.96,33.10 262.61,35.08 267.25,37.00 271.89,38.85 276.53,40.65 281.17,42.39 285.82,44.08 290.46,45.73 295.10,47.33 299.74,48.88 304.38,50.40 309.02,51.88 313.67,53.32 318.31,54.73 322.95,56.10 327.59,57.44 332.23,58.75 336.88,60.04 341.52,61.29 346.16,62.52 350.80,63.73 355.44,64.91 360.09,66.07 364.73,67.21 369.37,68.32 374.01,69.42 378.65,70.50 383.29,71.56 387.94,72.60 392.58,73.62 397.22,74.63 401.86,75.62 406.50,76.60 411.15,77.56 415.79,78.51 420.43,79.45 425.07,80.37 429.71,81.28 434.36,82.18 439.00,83.07 443.64,83.94 448.28,84.81 452.92,85.67 457.56,86.51 462.21,87.35 466.85,88.18 471.49,89.00 476.13,89.81 480.77,90.62 485.42,91.41 490.06,92.20 494.70,92.99 499.34,93.76 503.98,94.53 508.63,95.30 513.27,96.06 517.91,96.81 522.55,97.56 527.19,98.30 531.83,99.04 536.48,99.78 541.12,100.51 545.76,101.24 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,1000.96 86.22,744.99 90.86,632.82 95.50,566.08 100.14,520.52 104.78,486.82 109.42,460.58 114.07,439.37 118.71,421.75 123.35,406.80 127.99,393.90 132.63,382.61 137.28,372.62 141.92,363.69 146.56,355.63 151.20,348.32 155.84,341.65 160.49,335.51 165.13,329.84 169.77,324.59 174.41,319.69 179.05,315.12 183.69,310.83 188.34,306.80 192.98,303.00 197.62,299.40 202.26,296.00 206.90,292.76 211.55,289.68 216.19,286.74 220.83,283.94 225.47,281.26 230.11,278.69 234.75,276.22 239.40,273.85 244.04,271.57 248.68,269.37 253.32,267.25 257.96,265.20 262.61,263.23 267.25,261.31 271.89,259.46 276.53,257.66 281.17,255.92 285.82,254.23 290.46,252.58 295.10,250.98 299.74,249.43 304.38,247.91 309.02,246.43 313.67,244.99 318.31,243.58 322.95,242.21 327.59,240.87 332.23,239.55 336.88,238.27 341.52,237.01 346.16,235.78 350.80,234.58 355.44,233.40 360.09,232.24 364.73,231.10 369.37,229.98 374.01,228.89 378.65,227.81 383.29,226.75 387.94,225.71 392.58,224.69 397.22,223.68 401.86,222.69 406.50,221.71 411.15,220.75 415.79,219.80 420.43,218.86 425.07,217.94 429.71,217.03 434.36,216.13 439.00,215.24 443.64,214.36 448.28,213.50 452.92,212.64 457.56,211.79 462.21,210.96 466.85,210.13 471.49,209.31 476.13,208.49 480.77,207.69 485.42,206.89 490.06,206.10 494.70,205.32 499.34,204.54 503.98,203.77 508.63,203.01 513.27,202.25 517.91,201.50 522.55,200.75 527.19,200.00 531.83,199.26 536.48,198.53 541.12,197.80 545.76,197.07 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<line x1='69.84' y1='206.46' x2='91.44' y2='206.46' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<text x='94.14' y='210.76' style='font-size: 12.00px;fill: #9E9E9E; font-family: "Arial";' textLength='84.33px' lengthAdjust='spacingAndGlyphs'>Cook's distance</text>
</g>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
<line x1='545.76' y1='197.07' x2='545.76' y2='101.24' style='stroke-width: 0.75;' />
<line x1='545.76' y1='197.07' x2='545.76' y2='197.07' style='stroke-width: 0.75;' />
<line x1='545.76' y1='183.04' x2='545.76' y2='183.04' style='stroke-width: 0.75;' />
<line x1='545.76' y1='115.27' x2='545.76' y2='115.27' style='stroke-width: 0.75;' />
<line x1='545.76' y1='101.24' x2='545.76' y2='101.24' style='stroke-width: 0.75;' />
<text x='549.36' y='200.29' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>1</text>
<text x='549.36' y='186.26' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='12.50px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<text x='549.36' y='118.49' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='12.50px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<text x='549.36' y='104.46' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>1</text>
<text x='302.40' y='52.56' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='121.39px' lengthAdjust='spacingAndGlyphs'>Residuals vs Leverage</text>
<text x='345.08' y='76.88' text-anchor='end' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>6</text>
<text x='524.13' y='198.02' text-anchor='end' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>7</text>
<text x='379.32' y='203.88' text-anchor='end' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>9</text>
</g>
</g>
</svg>
*)
(**
That's it - while simple, we hope this example illustrate
how you would go about to use any existing R statistical package.
While the details would differ, the general approach would
remain the same. Happy modelling!

*)
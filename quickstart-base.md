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

```fsharp
open RProvider
open RProvider.Operators

open RProvider.graphics
open RProvider.stats
```

Once the libraries and packages have been loaded,
Imagine that our true model is

Y = 5.0 + 3.0 * X1 - 2.0 * X2 + noise

Let's generate a fake dataset using F# that follows this model:

```fsharp
// Random number generator
let rng = System.Random()
let rand () = rng.NextDouble()

// Generate fake X1 and X2 
let X1s = [ for i in 0 .. 9 -> 10. * rand () ]
let X2s = [ for i in 0 .. 9 -> 5. * rand () ]

// Build Ys, following the "true" model
let Ys = [ for i in 0 .. 9 -> 5. + 3. * X1s.[i] - 2. * X2s.[i] + rand () ]
```

Using linear regression on this dataset, we should be able to
estimate the coefficients 5.0, 3.0 and -2.0, with some imprecision
due to the "noise" part.

Let's first put our dataset into a R dataframe; this allows us
to name our vectors, and use these names in R formulas afterwards:

```fsharp
let dataset = [ 
    "Y" => Ys
    "X1" => X1s
    "X2" => X2s ] |> R.data_frame
```

We can now use R to perform a linear regression.
We call the [R.lm function](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/lm.html),
passing it the formula we want to estimate.
(See the [R manual on formulas](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/formula.html)
for more on their somewhat esoteric construction)

```fsharp
let result = R.lm(formula = "Y~X1+X2", data = dataset)
```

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

```fsharp
let coefficients = result?coefficients.AsVector().AsReal()
let residuals = result?residuals.AsVector().AsReal()
```

We can also produce summary statistics about our model,
like R^2, which measures goodness-of-fit - close to 0
indicates a very poor fit, and close to 1 a good fit.
See [R docs for the details on Summary](http://stat.ethz.ch/R-manual/R-patched/library/stats/html/summary.lm.html).

```fsharp
let summary = R.summary result

summary?``r.squared``.AsScalar()
```

```
NumericS
  { Sexp = { Ptr = RBridge.RSafeHandle
           EngineId = 53127871-a737-4295-a022-19b2db279f90 } }
```

Finally, we can directly pass results, which is a R expression,
to R.plot, to produce some fancy charts describing our model:

```fsharp
Graphics.svg 8 4 (fun _ -> R.plot result)
```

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
<line x1='77.07' y1='214.56' x2='491.07' y2='214.56' style='stroke-width: 0.75;' />
<line x1='77.07' y1='214.56' x2='77.07' y2='221.76' style='stroke-width: 0.75;' />
<line x1='159.87' y1='214.56' x2='159.87' y2='221.76' style='stroke-width: 0.75;' />
<line x1='242.67' y1='214.56' x2='242.67' y2='221.76' style='stroke-width: 0.75;' />
<line x1='325.47' y1='214.56' x2='325.47' y2='221.76' style='stroke-width: 0.75;' />
<line x1='408.27' y1='214.56' x2='408.27' y2='221.76' style='stroke-width: 0.75;' />
<line x1='491.07' y1='214.56' x2='491.07' y2='221.76' style='stroke-width: 0.75;' />
<text x='77.07' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.0</text>
<text x='159.87' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.1</text>
<text x='242.67' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.2</text>
<text x='325.47' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.3</text>
<text x='408.27' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.4</text>
<text x='491.07' y='240.48' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='16.67px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<line x1='59.04' y1='185.50' x2='59.04' y2='84.00' style='stroke-width: 0.75;' />
<line x1='59.04' y1='185.50' x2='51.84' y2='185.50' style='stroke-width: 0.75;' />
<line x1='59.04' y1='151.67' x2='51.84' y2='151.67' style='stroke-width: 0.75;' />
<line x1='59.04' y1='117.83' x2='51.84' y2='117.83' style='stroke-width: 0.75;' />
<line x1='59.04' y1='84.00' x2='51.84' y2='84.00' style='stroke-width: 0.75;' />
<text transform='translate(41.76,185.50) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='10.67px' lengthAdjust='spacingAndGlyphs'>-2</text>
<text transform='translate(41.76,151.67) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='10.67px' lengthAdjust='spacingAndGlyphs'>-1</text>
<text transform='translate(41.76,117.83) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='6.67px' lengthAdjust='spacingAndGlyphs'>0</text>
<text transform='translate(41.76,84.00) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='6.67px' lengthAdjust='spacingAndGlyphs'>1</text>
<polygon points='59.04,214.56 545.76,214.56 545.76,59.04 59.04,59.04 ' style='stroke-width: 0.75;' />
<text x='302.40' y='269.28' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='50.03px' lengthAdjust='spacingAndGlyphs'>Leverage</text>
<text transform='translate(12.96,136.80) rotate(-90)' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='122.06px' lengthAdjust='spacingAndGlyphs'>Standardized residuals</text>
</g>
<g clip-path='url(#cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng==)'>
<circle cx='345.15' cy='123.27' r='2.70' style='stroke-width: 0.75;' />
<circle cx='527.73' cy='198.87' r='2.70' style='stroke-width: 0.75;' />
<circle cx='267.96' cy='142.73' r='2.70' style='stroke-width: 0.75;' />
<circle cx='171.11' cy='96.58' r='2.70' style='stroke-width: 0.75;' />
<circle cx='383.28' cy='74.73' r='2.70' style='stroke-width: 0.75;' />
<circle cx='375.36' cy='89.66' r='2.70' style='stroke-width: 0.75;' />
<circle cx='218.23' cy='83.61' r='2.70' style='stroke-width: 0.75;' />
<circle cx='366.61' cy='104.34' r='2.70' style='stroke-width: 0.75;' />
<circle cx='282.88' cy='160.30' r='2.70' style='stroke-width: 0.75;' />
<circle cx='316.36' cy='118.97' r='2.70' style='stroke-width: 0.75;' />
<polyline points='171.11,88.39 218.23,110.34 267.96,129.54 282.88,138.29 316.36,129.55 345.15,111.69 366.61,96.78 375.36,89.99 383.28,83.48 527.73,197.90 ' style='stroke-width: 0.75; stroke: #DF536B;' />
<line x1='59.04' y1='117.83' x2='545.76' y2='117.83' style='stroke-width: 0.75; stroke: #BEBEBE; stroke-dasharray: 1.00,3.00;' />
<line x1='77.07' y1='214.56' x2='77.07' y2='59.04' style='stroke-width: 0.75; stroke: #BEBEBE; stroke-dasharray: 1.00,3.00;' />
</g>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
<text x='302.40' y='283.68' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='403.58px' lengthAdjust='spacingAndGlyphs'>(function (formula, data, subset, weights, na.action, method = "qr", model  ...</text>
</g>
<g clip-path='url(#cpNTkuMDR8NTQ1Ljc2fDU5LjA0fDIxNC41Ng==)'>
<polyline points='81.57,-442.34 86.22,-274.22 90.86,-200.59 95.50,-156.80 100.14,-126.92 104.78,-104.85 109.42,-87.66 114.07,-73.77 118.71,-62.25 123.35,-52.47 127.99,-44.05 132.63,-36.67 137.28,-30.15 141.92,-24.32 146.56,-19.08 151.20,-14.32 155.84,-9.97 160.49,-5.98 165.13,-2.29 169.77,1.12 174.41,4.30 179.05,7.27 183.69,10.04 188.34,12.66 192.98,15.12 197.62,17.44 202.26,19.65 206.90,21.74 211.55,23.72 216.19,25.62 220.83,27.42 225.47,29.15 230.11,30.81 234.75,32.39 239.40,33.91 244.04,35.38 248.68,36.79 253.32,38.14 257.96,39.45 262.61,40.72 267.25,41.94 271.89,43.12 276.53,44.27 281.17,45.38 285.82,46.46 290.46,47.50 295.10,48.52 299.74,49.51 304.38,50.47 309.02,51.40 313.67,52.31 318.31,53.20 322.95,54.07 327.59,54.92 332.23,55.74 336.88,56.55 341.52,57.34 346.16,58.11 350.80,58.86 355.44,59.60 360.09,60.33 364.73,61.04 369.37,61.73 374.01,62.41 378.65,63.08 383.29,63.74 387.94,64.38 392.58,65.02 397.22,65.64 401.86,66.25 406.50,66.85 411.15,67.44 415.79,68.03 420.43,68.60 425.07,69.16 429.71,69.72 434.36,70.27 439.00,70.81 443.64,71.34 448.28,71.86 452.92,72.38 457.56,72.89 462.21,73.39 466.85,73.89 471.49,74.38 476.13,74.87 480.77,75.35 485.42,75.82 490.06,76.29 494.70,76.75 499.34,77.21 503.98,77.66 508.63,78.11 513.27,78.56 517.91,79.00 522.55,79.43 527.19,79.86 531.83,80.29 536.48,80.71 541.12,81.13 545.76,81.55 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,678.00 86.22,509.88 90.86,436.25 95.50,392.47 100.14,362.59 104.78,340.51 109.42,323.32 114.07,309.44 118.71,297.91 123.35,288.14 127.99,279.71 132.63,272.33 137.28,265.81 141.92,259.99 146.56,254.74 151.20,249.98 155.84,245.63 160.49,241.64 165.13,237.95 169.77,234.54 174.41,231.36 179.05,228.40 183.69,225.62 188.34,223.00 192.98,220.54 197.62,218.22 202.26,216.02 206.90,213.93 211.55,211.94 216.19,210.04 220.83,208.24 225.47,206.51 230.11,204.86 234.75,203.27 239.40,201.75 244.04,200.28 248.68,198.88 253.32,197.52 257.96,196.21 262.61,194.94 267.25,193.72 271.89,192.54 276.53,191.39 281.17,190.28 285.82,189.20 290.46,188.16 295.10,187.14 299.74,186.16 304.38,185.19 309.02,184.26 313.67,183.35 318.31,182.46 322.95,181.59 327.59,180.75 332.23,179.92 336.88,179.11 341.52,178.32 346.16,177.55 350.80,176.80 355.44,176.06 360.09,175.34 364.73,174.63 369.37,173.93 374.01,173.25 378.65,172.58 383.29,171.92 387.94,171.28 392.58,170.65 397.22,170.02 401.86,169.41 406.50,168.81 411.15,168.22 415.79,167.64 420.43,167.06 425.07,166.50 429.71,165.94 434.36,165.40 439.00,164.86 443.64,164.32 448.28,163.80 452.92,163.28 457.56,162.77 462.21,162.27 466.85,161.77 471.49,161.28 476.13,160.79 480.77,160.31 485.42,159.84 490.06,159.37 494.70,158.91 499.34,158.45 503.98,158.00 508.63,157.55 513.27,157.11 517.91,156.67 522.55,156.23 527.19,155.80 531.83,155.37 536.48,154.95 541.12,154.53 545.76,154.11 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,-674.37 86.22,-436.62 90.86,-332.48 95.50,-270.56 100.14,-228.31 104.78,-197.08 109.42,-172.77 114.07,-153.14 118.71,-136.84 123.35,-123.02 127.99,-111.10 132.63,-100.67 137.28,-91.45 141.92,-83.21 146.56,-75.79 151.20,-69.05 155.84,-62.90 160.49,-57.26 165.13,-52.05 169.77,-47.22 174.41,-42.73 179.05,-38.53 183.69,-34.60 188.34,-30.91 192.98,-27.43 197.62,-24.14 202.26,-21.02 206.90,-18.07 211.55,-15.26 216.19,-12.58 220.83,-10.02 225.47,-7.58 230.11,-5.24 234.75,-3.00 239.40,-0.85 244.04,1.22 248.68,3.22 253.32,5.14 257.96,6.99 262.61,8.78 267.25,10.51 271.89,12.18 276.53,13.80 281.17,15.37 285.82,16.89 290.46,18.37 295.10,19.81 299.74,21.21 304.38,22.56 309.02,23.89 313.67,25.18 318.31,26.43 322.95,27.66 327.59,28.85 332.23,30.02 336.88,31.16 341.52,32.28 346.16,33.37 350.80,34.44 355.44,35.48 360.09,36.51 364.73,37.51 369.37,38.49 374.01,39.46 378.65,40.40 383.29,41.33 387.94,42.24 392.58,43.14 397.22,44.02 401.86,44.89 406.50,45.74 411.15,46.57 415.79,47.40 420.43,48.21 425.07,49.00 429.71,49.79 434.36,50.56 439.00,51.33 443.64,52.08 448.28,52.82 452.92,53.55 457.56,54.28 462.21,54.99 466.85,55.69 471.49,56.39 476.13,57.07 480.77,57.75 485.42,58.42 490.06,59.08 494.70,59.74 499.34,60.39 503.98,61.03 508.63,61.66 513.27,62.29 517.91,62.91 522.55,63.53 527.19,64.14 531.83,64.74 536.48,65.34 541.12,65.93 545.76,66.52 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<polyline points='81.57,910.03 86.22,672.28 90.86,568.14 95.50,506.22 100.14,463.97 104.78,432.74 109.42,408.44 114.07,388.80 118.71,372.50 123.35,358.68 127.99,346.76 132.63,336.33 137.28,327.11 141.92,318.87 146.56,311.45 151.20,304.71 155.84,298.57 160.49,292.92 165.13,287.71 169.77,282.88 174.41,278.39 179.05,274.19 183.69,270.26 188.34,266.57 192.98,263.09 197.62,259.80 202.26,256.68 206.90,253.73 211.55,250.92 216.19,248.24 220.83,245.68 225.47,243.24 230.11,240.90 234.75,238.66 239.40,236.51 244.04,234.44 248.68,232.44 253.32,230.52 257.96,228.67 262.61,226.88 267.25,225.16 271.89,223.48 276.53,221.86 281.17,220.29 285.82,218.77 290.46,217.29 295.10,215.85 299.74,214.46 304.38,213.10 309.02,211.77 313.67,210.49 318.31,209.23 322.95,208.00 327.59,206.81 332.23,205.64 336.88,204.50 341.52,203.38 346.16,202.29 350.80,201.22 355.44,200.18 360.09,199.15 364.73,198.15 369.37,197.17 374.01,196.20 378.65,195.26 383.29,194.33 387.94,193.42 392.58,192.52 397.22,191.64 401.86,190.78 406.50,189.93 411.15,189.09 415.79,188.27 420.43,187.46 425.07,186.66 429.71,185.87 434.36,185.10 439.00,184.33 443.64,183.58 448.28,182.84 452.92,182.11 457.56,181.39 462.21,180.67 466.85,179.97 471.49,179.28 476.13,178.59 480.77,177.91 485.42,177.24 490.06,176.58 494.70,175.92 499.34,175.28 503.98,174.63 508.63,174.00 513.27,173.37 517.91,172.75 522.55,172.14 527.19,171.53 531.83,170.92 536.48,170.32 541.12,169.73 545.76,169.14 ' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<line x1='69.84' y1='206.46' x2='91.44' y2='206.46' style='stroke-width: 0.75; stroke: #9E9E9E; stroke-dasharray: 4.00,4.00;' />
<text x='94.14' y='210.76' style='font-size: 12.00px;fill: #9E9E9E; font-family: "Arial";' textLength='84.33px' lengthAdjust='spacingAndGlyphs'>Cook's distance</text>
</g>
<g clip-path='url(#cpMC4wMHw1NzYuMDB8MC4wMHwyODguMDA=)'>
<line x1='545.76' y1='169.14' x2='545.76' y2='66.52' style='stroke-width: 0.75;' />
<line x1='545.76' y1='169.14' x2='545.76' y2='169.14' style='stroke-width: 0.75;' />
<line x1='545.76' y1='154.11' x2='545.76' y2='154.11' style='stroke-width: 0.75;' />
<line x1='545.76' y1='81.55' x2='545.76' y2='81.55' style='stroke-width: 0.75;' />
<line x1='545.76' y1='66.52' x2='545.76' y2='66.52' style='stroke-width: 0.75;' />
<text x='549.36' y='172.37' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>1</text>
<text x='549.36' y='157.34' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='12.50px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<text x='549.36' y='84.77' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='12.50px' lengthAdjust='spacingAndGlyphs'>0.5</text>
<text x='549.36' y='69.74' style='font-size: 9.00px;fill: #9E9E9E; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>1</text>
<text x='302.40' y='52.56' text-anchor='middle' style='font-size: 12.00px; font-family: "Arial";' textLength='121.39px' lengthAdjust='spacingAndGlyphs'>Residuals vs Leverage</text>
<text x='524.13' y='203.88' text-anchor='end' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>2</text>
<text x='379.68' y='76.88' text-anchor='end' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>5</text>
<text x='286.48' y='165.31' style='font-size: 9.00px; font-family: "Arial";' textLength='5.00px' lengthAdjust='spacingAndGlyphs'>9</text>
</g>
</g>
</svg>

That's it - while simple, we hope this example illustrate
how you would go about to use any existing R statistical package.
While the details would differ, the general approach would
remain the same. Happy modelling!

#Requires -Version 7.0
param(
    [string]$BaseUrl = 'http://localhost:5080',
    [string]$Filter = 'soba bosch'
)

$ErrorActionPreference = 'Stop'

function Invoke-ProductRequest([string]$Path, [int]$ExpectedStatus) {
    $response = Invoke-WebRequest -Uri "$BaseUrl/api/Product/$Path" -SkipHttpErrorCheck
    if ($response.StatusCode -ne $ExpectedStatus) {
        throw "$Path returned $($response.StatusCode), expected $ExpectedStatus."
    }
    if ($ExpectedStatus -eq 200) {
        ConvertFrom-Json -InputObject $response.Content -NoEnumerate
    }
}

Invoke-ProductRequest 'get_search_products' 400
Invoke-ProductRequest 'get_product_details' 400
Invoke-ProductRequest 'get_search_products?filter=%20' 400
Invoke-ProductRequest 'get_product_details?productCode=%20' 400

$missing = [guid]::NewGuid().ToString('N').Substring(0, 30)
Invoke-ProductRequest "get_product_details?productCode=$missing" 204
$empty = Invoke-ProductRequest "get_search_products?filter=$missing" 200
if ($empty -isnot [array] -or $empty.Count -ne 0) { throw 'Expected an empty JSON array.' }

$items = Invoke-ProductRequest "get_search_products?filter=$([uri]::EscapeDataString($Filter))" 200
if ($items -isnot [array]) { throw 'Expected search results as a JSON array.' }
foreach ($result in $items) {
    if ($result.wholesalePrice -isnot [double] -and $result.wholesalePrice -isnot [long]) {
        throw 'Expected a numeric wholesalePrice in every search result.'
    }
}
$item = $items | Where-Object Price -GT 0 | Select-Object -First 1
if (!$item) { throw 'Choose a filter matching an in-stock product with a price.' }
if (!$item.longDescription -or $item.balance -le 0) { throw 'Invalid search result.' }

$details = Invoke-ProductRequest "get_product_details?productCode=$([uri]::EscapeDataString($item.productCode))" 200
if ($details.code -ne $item.productCode -or $details.id -ne $item.productCode -or
    $details.description -ne $item.productDesc -or $details.price -ne $item.price -or
    $details.wholesalePrice -isnot $item.wholesalePrice.GetType() -or
    $details.wholesalePrice -ne $item.wholesalePrice -or
    $details.balance -ne $item.balance -or $details.quantity -ne $item.balance -or
    $details.additionalInformation -isnot [array]) {
    throw 'Product details do not match the search result or the expected JSON format.'
}
Write-Output "Product API checks passed for $($item.productCode)."

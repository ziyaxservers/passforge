# passforge

Secure password generator + strength auditor. Written in C#.

## Features

- crypto-secure RNG (rejection sampling), random and pronounceable modes
- strength auditor: entropy, common-word/keyboard/sequence checks, crack-time
- split into Generator/Strength/Program (.NET 8)

## Build

```
dotnet build -c Release
```

## Usage

```
dotnet run -- gen -n 5
dotnet run -- gen -p -s 4
dotnet run -- check 'hunter2'
```

## Requirements

.NET 8 SDK.

## Scope / ethics

A security tool — only use it against systems you own or are explicitly authorised to test.

## Credits & license

Reworked from [mkropat/MlkPwgen](https://github.com/mkropat/MlkPwgen) by Michael Kropat,
used under the MIT License (kept in `LICENSE`). This version is a substantial
rewrite — restructured into multiple files/packages with new features — and significant
new code is Copyright (c) 2026, released under the same MIT License.

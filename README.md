# MJML.NET

A blazingly-fast (10x) unofficial port of [MJML 5](https://mjml.io/) (by [MailJet](https://www.mailjet.com/)) to [.NET 8 to 10](https://dotnet.microsoft.com/), with opt-in output of MJML 6.0.0-alpha.1.

[![Nuget](https://img.shields.io/nuget/v/jcamp.MjmlNet)](https://www.nuget.org/packages/jcamp.MjmlNet)

## About This Fork

This is a fork of [Mjml.Net](https://github.com/SebastianStehle/mjml-net) by Sebastian Stehle and Liam Riddell. It adds:

* MJML 5.4.1 output by default. This is a breaking change for users of Mjml.Net 4.x, which renders MJML 4.
* Opt-in MJML 6.0.0-alpha.1 output with `new MjmlRenderer(MjmlVersion.Mjml6)`, as a preview (see "MJML 6").
* .NET 8 to 10 and Native AOT support.
* Performance work for the MJML 5 and MJML 6 modes.

The fork is on NuGet as [`jcamp.MjmlNet`](https://www.nuget.org/packages/jcamp.MjmlNet) and [`jcamp.MjmlNet.PostProcessors`](https://www.nuget.org/packages/jcamp.MjmlNet.PostProcessors):

```bash
dotnet add package jcamp.MjmlNet
```

```bash
dotnet add package jcamp.MjmlNet.PostProcessors
```

Only the package IDs are new. The assemblies and the namespace are still `Mjml.Net`, so switching from `Mjml.Net` only means replacing the `PackageReference`.

## Introduction

`MJML` is a markup language created by [Mailjet](https://www.mailjet.com/) and designed to reduce the pain of coding a responsive email. Its semantic syntax makes the language easy and straightforward while its rich standard components library shortens your development time and lightens your email codebase. MJML’s open-source engine takes care of translating the `MJML` you wrote into responsive HTML.

[![MJML by Mailjet](https://mjml.io/assets/img/litmus/mjmlbymailjet.png)](https://mjml.io)

[![A responsive email built with MJML](https://cloud.githubusercontent.com/assets/6558790/12450760/ee034178-bf85-11e5-9dda-98d0c8f9f8d6.png)](https://mjml.io)

You can find out more about MJML from the official website: **[Official Website](https://mjml.io/)** | **[Official Documentation](https://documentation.mjml.io/)** | **[Official Onboarding](https://mjml.io/getting-started-onboard)**

## Usage

Firstly, you'll need to reference the [`jcamp.MjmlNet` NuGet Package](https://www.nuget.org/packages/jcamp.MjmlNet/) into your project.

```bash
dotnet add package jcamp.MjmlNet
```

Secondly, include `Mjml.NET` namespace into your project.
```csharp
using Mjml.Net;
```

Finally, the boilerplate code.
```csharp
public static void Main (string[] args) {
    var mjmlRenderer = new MjmlRenderer();

    string text = @"
        <mjml>
            <mj-head>
                <mj-title>Hello World Example</mj-title>
            </mj-head>
            <mj-body>
                <mj-section>
                    <mj-column>
                        <mj-text>
                            Hello World!
                        </mj-text>
                    </mj-column>
                </mj-section>
            </mj-body>
        </mjml>";

    var options = new MjmlOptions
    {
        Beautify = false
    };

    var (html, errors) = mjmlRenderer.Render(text, options);
}
```
### **Before Version 2.0.0**: XML Cleanup

MJML is not necessarily valid XML. To allow the XML parser to work properly, the MJML string needs to be sanitized before you render it. You can use the method ` FixXML` for that. If you store the MJML text in the database, it is store to keep the original version and the sanitized version. With version 2.0 we moved to html parser that follows the official standards and can therefore accept any kind of HTML input. More about this under "Known Issues".

```csharp
public static void Main (string[] args) {
    var mjmlRenderer = new MjmlRenderer();

    string text = @"
          <mjml>
              <mj-head>
                  <mj-title>Hello World Example</mj-title>
              </mj-head>
              <mj-body>
                  <mj-section>
                      <mj-column>
                          <mj-text>
                              Hello World!
                          </mj-text>
                      </mj-column>
                  </mj-section>
              </mj-body>
          </mjml>";

    var options = new MjmlOptions
    {
        Beautify = false
    };

    var xml = mjmlRenderer.FixXML(text, options);

    var (html, errors) = mjmlRenderer.Render(xml, options).Html;
}
```

### MJML 6

By default the renderer produces the output of MJML 5.4.1. Pass `MjmlVersion.Mjml6` to the constructor to render like MJML 6.0.0-alpha.1 instead:

```csharp
var mjmlRenderer = new MjmlRenderer(MjmlVersion.Mjml6);

var (html, errors) = mjmlRenderer.Render(text, options);
```

The MJML 6 mode is a prerelease feature, because MJML 6 itself is still an alpha version. It supports:

* The new HTML of the components, the new defaults and the new attributes, like the ARIA attributes, `container-border-radius`, `multiline` on `mj-button`, `normalize-elements` on `mj-text` and `fill-space` on `mj-preview`.
* `support-outlook-classic="false"` and `support-dark-mode="true"` on the `mjml` element.
* The dark mode attributes with the `--dark` suffix, including dark images for Outlook.com with `support-dark-mode-image="outlook"`.
* The responsive attributes with the `--responsive` suffix and the responsive layouts of `mj-navbar`, `mj-social` and `mj-table` (`layout--responsive`).

Like MJML, the MJML 6 mode inlines the styles of `<mj-style inline="inline">`, which needs the post processor (see "Inline Styles and Html Attributes").

### Large Emails

For large emails or high-volume sending, prefer `Render(string mjml, TextWriter output, MjmlOptions? options)` and write the HTML straight to its destination, for example a `StreamWriter` over a file stream. A result string of more than about 42,500 characters lands on the large object heap, which is only collected by gen2 garbage collections. The `TextWriter` overload never creates that string.

```csharp
using var stream = File.Create("email.html");
using var writer = new StreamWriter(stream);

var errors = mjmlRenderer.Render(text, writer, options);
```

Rendering the 21 benchmark templates this way was about 19 to 26% faster and caused no gen2 collections. With the string result there were about 300 to 500 gen2 collections per 1000 passes over the templates, roughly one every 40 to 70 renders (BenchmarkDotNet, workstation GC). The number of gen2 collections depends on the GC mode and the machine.

There is no async version of this overload, and it does not run post processors. With post processors use `RenderAsync`, which always builds the HTML as a string. The writes are synchronous, so ASP.NET Core does not allow a writer over the response body unless `AllowSynchronousIO` is enabled.

## Options
You can also specify options to the MJML parser.

| Name             | Data Type                           | Default | Description                                                                                                                                                                                                         |
|------------------|-------------------------------------|---------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Beautify         | bool                                | true    | True to beatify the HTML. Impacts performance (slower).                                                                                                                                                             |
| Breakpoint       | string                              | 480px   | The default breakpoint to switch to mobile view.                                                                                                                                                                    |
| FileLoader       | IFileLoader?                        | null    | The file path loader for &lt;mj-include path="..." type="..."&gt; which handles loading the files from the specified path attribute. For example, SqlDatabaseFileLoader, InMemoryFileLoader, DiskFileLoader, etc... |
| Fonts            | IReadOnlyDictionary<string, Font[]> | Preset  | A list of supported default fonts.                                                                                                                                                                                  |
| ForceOWAQueries  | bool                                | false   | True to enable media queries for OWA.                                                                                                                                                                               |
| IdGenerator      | IIdGenerator                        | Preset  | The ID generator to create random values for attributes like Ids.                                                                                                                                                   |
| KeepComments     | bool                                | false   | True to keep comments.                                                                                                                                                                                              |
| Lax              | bool                                | false   | In lax mode some errors in the XML will be fixed. Only work when the MJML is passed in as string. Do not turn this on in production, because it can hurt performance.                                               |
| Minify           | bool                                | false   | True to minify the HTML. (**deprecated with version 2.0.0**)
| PostProcessors   | IPostProcessor[]?                   | []      | The post processors that will process the HTML, after rendering.                                                                                                                                                    |
| Styles           | Style[]?                            | []      | A list of custom styles.                                                                                                                                                                                            |
| ValidatorFactory | IValidatorFactory?                  | null    | The current validator, which also defines the validation mode.                                                                                                                                                      |
| XmlEntities      | IReadOnlyDictionary<string, string> | Preset  | A list of supported XML entities (**deprecated with version 1.16.0**)                                                                                                                                               |

## Supported Components

`MJML.NET` tries to implement all functionality `1-2-1` with the MJML project and currently targets MJML 5.4.1, and MJML 6.0.0-alpha.1 in the MJML 6 mode. However, due to JavaScript not being a typed language this means there has been considerate refactoring to the code to make it more aligned with C# typed requirements. 

Some tests compare the output with the official MJML compiler of both versions. They use the versions pinned in `Tests/node5/package.json` and `Tests/node6/package.json`, so install them once with `npm ci --prefix Tests/node5` and `npm ci --prefix Tests/node6` (Node.js 22.22, 24.15 or later, as required by their dependencies).

| Type | Component                                                               | Implemented        | Tests              | State            |
|------|-------------------------------------------------------------------------|--------------------|--------------------|------------------|
| Core | [mjml](https://documentation.mjml.io/#mjml)                             | :white_check_mark: | :white_check_mark: | Feature Complete |
| Core | [mj-head](https://documentation.mjml.io/#mj-head)                       | :white_check_mark: | :white_check_mark: | Feature Complete |
| Core | [mj-body](https://documentation.mjml.io/#mj-body)                       | :white_check_mark: | :white_check_mark: | Feature Complete |
| Core | [mj-include](https://documentation.mjml.io/#mj-include)                 | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-attributes](https://documentation.mjml.io/#mj-attributes)           | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | `mj-class`                                                              | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | `mj-all`                                                                | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-breakpoint](https://documentation.mjml.io/#mj-breakpoint)           | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-font](https://documentation.mjml.io/#mj-font)                       | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-html-attributes](https://documentation.mjml.io/#mj-html-attributes) | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-preview](https://documentation.mjml.io/#mj-preview)                 | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-style](https://documentation.mjml.io/#mj-style)                     | :white_check_mark: | :white_check_mark: | Feature Complete |
| Head | [mj-title](https://documentation.mjml.io/#mj-title)                     | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-accordion](https://documentation.mjml.io/#mj-accordion)             | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-button](https://documentation.mjml.io/#mj-button)                   | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-carousel](https://documentation.mjml.io/#mj-carousel)               | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-column](https://documentation.mjml.io/#mj-column)                   | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-divider](https://documentation.mjml.io/#mj-divider)                 | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-group](https://documentation.mjml.io/#mj-group)                     | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-hero](https://documentation.mjml.io/#mj-hero)                       | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-image](https://documentation.mjml.io/#mj-image)                     | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-navbar](https://documentation.mjml.io/#mj-navbar)                   | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-raw](https://documentation.mjml.io/#mj-raw)                         | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-section](https://documentation.mjml.io/#mj-section)                 | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-social](https://documentation.mjml.io/#mj-social)                   | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-spacer](https://documentation.mjml.io/#mj-spacer)                   | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-table](https://documentation.mjml.io/#mj-table)                     | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-text](https://documentation.mjml.io/#mj-text)                       | :white_check_mark: | :white_check_mark: | Feature Complete |
| Body | [mj-wrapper](https://documentation.mjml.io/#mj-wrapper)                 | :white_check_mark: | :white_check_mark: | Feature Complete |

## Inline Styles and Html Attributes

> EXPERIMENTAL FEATURE: There are a few bugs in the CSS library, therefore it is not recommended to use this feature in production yet.

MJML supports inline styles (see: https://documentation.mjml.io/#mj-style) and html attributes (see: https://documentation.mjml.io/#mj-html-attributes). These are an expensive feature and can only be done after rendering. Therefore we have introduced a new post processing step, that applies inline styles and attributes using the AngleSharp library. To reduce the dependencies this has been moved to a separate nuget package.

```bash
dotnet add package jcamp.MjmlNet.PostProcessors
```

You have to add the postprocessor to the options:

```csharp
var options = new MjmlOptions
{
    PostProcessors = [AngleSharpPostProcessor.Default]
};

var mjmlRenderer = new MjmlRenderer();
mjmlRenderer.AddHtmlAttributes();
var (html, errors) = await mjmlRenderer.RenderAsync(text, options);
```

Post processors can use async methods. Therefore we have introduced new methods to the mjml renderer. Only the asynchronous method variants will run post processors.

## Benchmarks

Performance was one of the key focuses for this project. We're aiming to support high
througput while mainintaing low memory footprint. Below are the benchmarks for every public MJML template compiled (beautified and minified). 

**Important: These tests do not include loading or saving the template from/to disk.**

If you'd like to run the benchmarks your self then you can run the `Mjml.Net.Benchmarks` project in `release` mode.

[//]: # (COMPARISON:START)

### Mjml.Net vs. MJML (JavaScript)

Rendering the 21 benchmark templates in-process, Mjml.Net 4.14.0 (.NET 10.0.11) is on average **11.28x faster** than MJML 4.18.0 (Node.js 24.19.0), with speedups between 4.72x and 19.13x per template.

| Renderer         | All templates (sum of medians) |
| ---------------- | ------------------------------ |
| Mjml.Net 4.14.0  | 7.04 ms                        |
| MJML 4.18.0 (JS) | 74.71 ms                       |

Measured on AMD Ryzen AI 9 HX 370 w/ Radeon 890M, 2026-09-16. See [benchmark.md](benchmark.md) for the results per template. Run `dotnet run -c Release --project Mjml.Net.Compare` to reproduce.

[//]: # (COMPARISON:END)

> **Note:** These numbers vary noticeably between runs. On the laptop used above, repeated runs gave average speedups between roughly 4.5x and 11x, probably because power management moves the benchmark between performance and efficiency cores. For reliable figures, run the comparison on a desktop or a dedicated build machine and compare several runs.

### BenchmarkDotNet
```
> .\Mjml.Net.Benchmark.exe
```

### Profiler
```
> .\Mjml.Net.Benchmark.exe -p -i 100
```

### Benchmark Specs
```ini
BenchmarkDotNet=v0.13.1, OS=Windows 10.0.19043.1586 (21H1/May2021Update)
Intel Core i7-4790 CPU 3.60GHz (Haswell), 1 CPU, 8 logical and 4 physical cores
.NET SDK=6.0.101
  [Host]     : .NET 6.0.1 (6.0.121.56705), X64 RyuJIT
  Job-YRBKPS : .NET 6.0.1 (6.0.121.56705), X64 RyuJIT

Jit=RyuJit  Platform=X64  IterationCount=100 
```
### Benchmark Key
```
MjmlTemplateFilePath : Value of the 'MjmlTemplateFilePath' parameter
Mean                 : Arithmetic mean of all measurements
Error                : Half of 99.9% confidence interval
StdDev               : Standard deviation of all measurements
Median               : Value separating the higher half of all measurements (50th percentile)
Allocated            : Allocated memory per single operation (managed only, inclusive, 1KB = 1024B)
1 us                 : 1 Microsecond (0.000001 sec)
```
### Benchmark Results

All times are in μs (1ms = 1000 μs)

| Method         | MjmlTemplateFilePath  | Mean        | Error     | StdDev    | Median      | Allocated    |
|----------------|-----------------------|-------------|-----------|-----------|-------------|--------------|
| **Beautified** | **Amario.mjml**       | **924.9**   | **7.24**  | **20.42** | **920.8**   | **810 KB**   |
| Minified       | Amario.mjml           | 980.1       | 25.57     | 75.39     | 974.1       | 810 KB       |
| **Beautified** | **Arturia.mjml**      | **438.2**   | **9.29**  | **27.38** | **438.9**   | **384 KB**   |
| Minified       | Arturia.mjml          | 430.0       | 8.62      | 25.28     | 430.9       | 384 KB       |
| **Beautified** | **Austin.mjml**       | **762.0**   | **13.06** | **38.30** | **759.7**   | **615 KB**   |
| Minified       | Austin.mjml           | 756.0       | 13.42     | 39.16     | 756.3       | 615 KB       |
| **Beautified** | **BlackFriday.mjml**  | **188.3**   | **4.39**  | **12.94** | **189.2**   | **186 KB**   |
| Minified       | BlackFriday.mjml      | 194.7       | 4.99      | 14.31     | 197.0       | 186 KB       |
| **Beautified** | **Card.mjml**         | **290.3**   | **7.10**  | **20.04** | **290.0**   | **259 KB**   |
| Minified       | Card.mjml             | 284.3       | 5.82      | 17.17     | 287.0       | 259 KB       |
| **Beautified** | **Christmas.mjml**    | **413.5**   | **8.55**  | **25.09** | **417.3**   | **360 KB**   |
| Minified       | Christmas.mjml        | 401.5       | 7.19      | 21.20     | 403.1       | 360 KB       |
| **Beautified** | **HappyNewYear.mjml** | **156.3**   | **3.30**  | **9.72**  | **156.4**   | **166 KB**   |
| Minified       | HappyNewYear.mjml     | 155.2       | 3.46      | 10.21     | 155.2       | 166 KB       |
| **Beautified** | **ManyHeroes.mjml**   | **705.7**   | **13.98** | **40.33** | **700.0**   | **830 KB**   |
| Minified       | ManyHeroes.mjml       | 667.6       | 9.15      | 26.41     | 653.7       | 830 KB       |
| **Beautified** | **OnePage.mjml**      | **414.9**   | **8.47**  | **24.58** | **403.5**   | **399 KB**   |
| Minified       | OnePage.mjml          | 424.5       | 9.15      | 26.83     | 416.4       | 399 KB       |
| **Beautified** | **Proof.mjml**        | **184.2**   | **2.90**  | **8.33**  | **181.6**   | **213 KB**   |
| Minified       | Proof.mjml            | 189.0       | 3.53      | 9.90      | 186.8       | 213 KB       |
| **Beautified** | **Racoon.mjml**       | **928.5**   | **8.38**  | **23.78** | **921.1**   | **810 KB**   |
| Minified       | Racoon.mjml           | 926.7       | 11.90     | 32.98     | 912.9       | 810 KB       |
| **Beautified** | **Reactivation.mjml** | **261.1**   | **4.12**  | **12.07** | **257.7**   | **259 KB**   |
| Minified       | Reactivation.mjml     | 263.5       | 5.63      | 16.34     | 260.6       | 259 KB       |
| **Beautified** | **RealEstate.mjml**   | **707.6**   | **11.65** | **33.43** | **701.2**   | **623 KB**   |
| Minified       | RealEstate.mjml       | 725.4       | 20.80     | 58.66     | 708.5       | 623 KB       |
| **Beautified** | **Recast.mjml**       | **674.6**   | **7.13**  | **20.12** | **666.0**   | **619 KB**   |
| Minified       | Recast.mjml           | 661.1       | 3.86      | 10.63     | 659.8       | 619 KB       |
| **Beautified** | **Receipt.mjml**      | **275.5**   | **2.64**  | **7.26**  | **272.8**   | **263 KB**   |
| Minified       | Receipt.mjml          | 274.5       | 1.93      | 5.50      | 272.8       | 263 KB       |
| **Beautified** | **Referral.mjml**     | **135.3**   | **0.75**  | **2.19**  | **134.9**   | **136 KB**   |
| Minified       | Referral.mjml         | 133.4       | 0.86      | 2.43      | 132.8       | 136 KB       |
| **Beautified** | **SpheroDroids.mjml** | **376.4**   | **2.28**  | **6.43**  | **374.7**   | **351 KB**   |
| Minified       | SpheroDroids.mjml     | 374.5       | 3.66      | 10.01     | 371.8       | 351 KB       |
| **Beautified** | **SpheroMini.mjml**   | **395.9**   | **4.43**  | **12.79** | **390.4**   | **368 KB**   |
| Minified       | SpheroMini.mjml       | 395.4       | 2.11      | 6.13      | 394.3       | 368 KB       |
| **Beautified** | **UGGRoyale.mjml**    | **1,126.0** | **6.03**  | **17.09** | **1,122.9** | **1,004 KB** |
| Minified       | UGGRoyale.mjml        | 1,154.0     | 10.93     | 31.89     | 1,142.2     | 1,004 KB     |
| **Beautified** | **Welcome.mjml**      | **125.1**   | **0.89**  | **2.49**  | **124.1**   | **131 KB**   |
| Minified       | Welcome.mjml          | 126.3       | 1.51      | 4.42      | 125.3       | 131 KB       |
| **Beautified** | **Worldly.mjml**      | **637.6**   | **3.21**  | **9.22**  | **634.9**   | **572 KB**   |
| Minified       | Worldly.mjml          | 629.6       | 4.24      | 11.60     | 627.9       | 572 KB       |

## Known Issues

### **Before Version 1.17.0**: Unknown HTML Entities

We are aware with an issue where by using HTML Character Entities (e.g. `&copy;`) are unknown and throw an unhandled exception during the rendering of the MJML document. This is because we use XmlReader as the main driver for parsing the MJML document.

The solution is to change the HTML Character Entity Names (e.g. `&copy;`) to there corresponding HTML Character Entity Number (e.g. `&#169;`) in the MJML document.
Here are some of the common HTML Character Entities:

| Result | Description                        | Entity Name | Entity Number |
|--------|------------------------------------|-------------|---------------|
|        | non-breaking space                 | `&nbsp;`    | `&#160;`      |
| <      | less than                          | `&lt`       | `&#60;`       |
| >      | greater than                       | `&gt;`      | `&#62;`       |
| &      | ampersand                          | `&amp;`     | `&#38;`       |
| "      | double quotation mark              | `&quot;`    | `&#34;`       |
| '      | single quotation mark (apostrophe) | `&apos;`    | `&#39;`       |
| ©      | copyright                          | `&copy;`    | `&#169;`      |
| ®      | registered trademark               | `&reg;`     | `&#174;`      |
| ™      | registered trademark               | `&trade;`   | `&#8482`      |

### **Before Version 2.0.0**: Non-encoded URL

We are aware of an issue with non-encoded URL's being recognized as character entities leading to an exception. This is because we use XmlReader as the main driver for parsing the MJML document. This solution is to URL encode all of the URLs in the template or turn on the lax mode with `options.Lax = true`.

### **Before Version 2.0.0**: Html tag that is not XML.

Some HTML tags are not valid HTML. Especially line break (`<br>`). Convert these tags to XHTML (`<br></br>` or `<br />`) or turn on the lax mode with `options.Lax = true`.

## Contribution

We really appreciate any contribution to the project to help provide a native version of MJML to C#. Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

## Appreciations

Once again, it's good to share some appreciation to the projects that make `MJML.NET` possible.

- [MJML](https://github.com/mjmlio/mjml)
- [MJML.NET V1](https://github.com/LiamRiddell/MJML.NET)

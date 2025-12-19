// using Microsoft.AspNetCore.Mvc;
// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;

// // NAMESPACE WAJIB
// using CMS.ContentEngine;
// using CMS.Websites;
// using CMS.DataEngine; 
// using CMS.Core;       
// using Kentico.Content.Web.Mvc;
// using Kentico.Web.Mvc; 
// using Kentico.Content.Web.Mvc.Routing;
// using CMS.Websites.Routing;

// // [PENTING] Jangan ada "using System.Linq;" di sini.

// namespace Kickstart.Web.Features.LanguageSelector
// {
//     public class LanguageSelectorViewModel
//     {
//         public string DisplayName { get; set; }
//         public string Code { get; set; }
//         public string Url { get; set; }
//         public bool IsCurrent { get; set; }
//     }

//     public class LanguageSelectorViewComponent : ViewComponent
//     {
//         private readonly IWebPageUrlRetriever urlRetriever;
//         private readonly IPreferredLanguageRetriever preferredLanguageRetriever;
//         private readonly IWebPageDataContextRetriever dataContextRetriever;
//         private readonly IContentQueryExecutor executor;
//         private readonly IInfoProvider<ContentLanguageInfo> languageProvider;
//         private readonly IWebsiteChannelContext channelContext; // Tambahkan ini lagi untuk nama channel

//         public LanguageSelectorViewComponent(
//             IWebPageUrlRetriever urlRetriever,
//             IPreferredLanguageRetriever preferredLanguageRetriever,
//             IWebPageDataContextRetriever dataContextRetriever,
//             IContentQueryExecutor executor,
//             IInfoProvider<ContentLanguageInfo> languageProvider,
//             IWebsiteChannelContext channelContext)
//         {
//             this.urlRetriever = urlRetriever;
//             this.preferredLanguageRetriever = preferredLanguageRetriever;
//             this.dataContextRetriever = dataContextRetriever;
//             this.executor = executor;
//             this.languageProvider = languageProvider;
//             this.channelContext = channelContext;
//         }

//         public async Task<IViewComponentResult> InvokeAsync()
//         {
//             // 1. Ambil Context
//             var context = dataContextRetriever.Retrieve();
//             if (context?.WebPage == null) return Content(string.Empty);

//             string currentLangCode = preferredLanguageRetriever.Get();
//             int currentPageID = context.WebPage.WebPageItemID;
//             string channelName = channelContext.WebsiteChannelName;

//             // 2. Query GUID (PERBAIKAN SYNTAX DI SINI)
//             var options = new ContentQueryExecutionOptions { ForPreview = false };
            
//             // Perhatikan pola 'config => config...'
//             var builder = new ContentItemQueryBuilder()
//                 .ForContentType("Kickstart.LandingPage", config => config
//                     .ForWebsite(channelName) // Penting untuk join tabel WebPage
//                     .Where(w => w.WhereEquals("WebPageItemID", currentPageID))
//                     .TopN(1)
//                 );

//             var result = await executor.GetResult(builder, row => row, options);
            
//             // Panggil LINQ manual
//             var pageData = System.Linq.Enumerable.FirstOrDefault(result);

//             if (pageData == null) return Content(string.Empty);

//             Guid pageGuid = pageData.GetValue<Guid>("WebPageGuid");

//             // 3. Ambil Bahasa
//             var allLanguages = await languageProvider.Get().GetEnumerableTypedResultAsync();

//             var model = new List<LanguageSelectorViewModel>();

//             foreach (var lang in allLanguages)
//             {
//                 try
//                 {
//                     var url = await urlRetriever.Retrieve(pageGuid, lang.ContentLanguageName);

//                     model.Add(new LanguageSelectorViewModel
//                     {
//                         DisplayName = lang.ContentLanguageDisplayName,
//                         Code = lang.ContentLanguageName,
//                         Url = url.RelativePath,
//                         IsCurrent = (lang.ContentLanguageName.Equals(currentLangCode, StringComparison.OrdinalIgnoreCase))
//                     });
//                 }
//                 catch
//                 {
//                     // Skip
//                 }
//             }

//             if (model.Count <= 1) return Content(string.Empty);

//             return View("~/Features/LanguageSelector/_LanguageSelector.cshtml", model);
//         }
//     }
// }
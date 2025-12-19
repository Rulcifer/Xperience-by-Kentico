using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// Namespace Wajib
using CMS.ContentEngine;
using CMS.Websites;
using CMS.Core;
using Kentico.Content.Web.Mvc; // Di sini ada IWebsiteChannelContext
using Kickstart;
using Kickstart.Web.Features.Navigation;
using CMS.Websites.Routing;

namespace Kickstart.Web.Features.PageTree
{
    public class PageTreeMenuViewComponent : ViewComponent
    {
        private readonly IContentQueryExecutor executor;
        private readonly IWebPageDataContextRetriever contextRetriever;
        private readonly IWebPageUrlRetriever urlRetriever;
        
        // [BARU]: Tambah Service Channel Context
        private readonly IWebsiteChannelContext websiteChannelContext;

        public PageTreeMenuViewComponent(
            IContentQueryExecutor executor,
            IWebPageDataContextRetriever contextRetriever,
            IWebPageUrlRetriever urlRetriever,
            IWebsiteChannelContext websiteChannelContext) // Inject di sini
        {
            this.executor = executor;
            this.contextRetriever = contextRetriever;
            this.urlRetriever = urlRetriever;
            this.websiteChannelContext = websiteChannelContext;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var context = contextRetriever.Retrieve();
            if (context?.WebPage == null) return Content(string.Empty);

            var options = new ContentQueryExecutionOptions { ForPreview = false };
            int currentPageID = context.WebPage.WebPageItemID;
            
            // Ambil Nama Website saat ini (Misal: "Kickstart")
            string channelName = websiteChannelContext.WebsiteChannelName;

            // -----------------------------------------------------------
            // LANGKAH 1: Ambil Parent
            // -----------------------------------------------------------
            var builderParent = new ContentItemQueryBuilder()
                .ForContentType(LandingPage.CONTENT_TYPE_NAME, config => config
                    // [KUNCI PERBAIKAN]: Tambahkan .ForWebsite
                    // Ini memaksa SQL melakukan JOIN ke tabel WebPageItem
                    .ForWebsite(channelName) 
                    .Where(w => w.WhereEquals(nameof(LandingPage.SystemFields.WebPageItemID), currentPageID))
                    .TopN(1)
                );

            var parentRawResult = await executor.GetResult(builderParent, row => row, options);
            var parentContainer = parentRawResult.FirstOrDefault();

            if (parentContainer == null) return Content(string.Empty);

            string parentPath = parentContainer.GetValue<string>(nameof(LandingPage.SystemFields.WebPageItemTreePath));
            
            if (string.IsNullOrEmpty(parentPath)) return Content(string.Empty);

            // -----------------------------------------------------------
            // LANGKAH 2: Ambil Children
            // -----------------------------------------------------------
            var builderChildren = new ContentItemQueryBuilder()
                .ForContentType(LandingPage.CONTENT_TYPE_NAME, config => config
                    // [KUNCI PERBAIKAN]: Tambahkan .ForWebsite di sini juga
                    .ForWebsite(channelName)
                    .Where(w => w.WhereStartsWith(nameof(LandingPage.SystemFields.WebPageItemTreePath), parentPath))
                    .Where(w => w.WhereNotEquals(nameof(LandingPage.SystemFields.WebPageItemID), currentPageID))
                    .OrderBy(nameof(LandingPage.SystemFields.WebPageItemOrder))
                );

            var childrenRawResult = await executor.GetResult(builderChildren, row => row, options);

            // -----------------------------------------------------------
            // LANGKAH 3: Mapping ke ViewModel
            // -----------------------------------------------------------
            var model = new List<NavigationItemViewModel>();
            int parentLevel = parentPath.Count(c => c == '/');

            foreach (var container in childrenRawResult)
            {
                string childPath = container.GetValue<string>(nameof(LandingPage.SystemFields.WebPageItemTreePath));
                
                if (string.IsNullOrEmpty(childPath)) continue;

                int childLevel = childPath.Count(c => c == '/');

                if (childLevel == parentLevel + 1)
                {
                    try
                    {
                        string childName = container.GetValue<string>(nameof(LandingPage.SystemFields.WebPageItemName));
                        Guid childGuid = container.GetValue<Guid>("WebPageGuid");

                        var url = await urlRetriever.Retrieve(childGuid, "en");
                        
                        model.Add(new NavigationItemViewModel
                        {
                            Title = childName,
                            Url = url.RelativePath
                        });
                    }
                    catch
                    {
                        // Skip error
                    }
                }
            }

            if (model.Count == 0) return Content(string.Empty);

            return View("~/Features/PageTree/PageTreeMenuViewComponent.cshtml", model);
        }
    }
}
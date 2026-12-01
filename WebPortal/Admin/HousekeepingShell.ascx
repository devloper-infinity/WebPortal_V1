<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HousekeepingShell.ascx.cs" Inherits="WebPortal.Admin.HousekeepingShell" %>
<div id="hkApp" class="hk-app" data-module="<%= System.IO.Path.GetFileNameWithoutExtension(Request.Path) %>">
  <header class="hk-hero"><div><div class="hk-eyebrow">OPERATIONS MANAGEMENT</div><h1 id="hkTitle">Housekeeping</h1><p>Attendance, cleaning work, quality checks, inventory and performance in one place.</p></div></header>
  <nav id="hkModuleTabs" class="hk-module-tabs" aria-label="Housekeeping module tabs" role="tablist" hidden></nav>
  <section id="hkFilters" class="hk-card hk-filters" hidden></section>
  <section id="hkKpis" class="hk-kpis" hidden></section>
  <section id="hkEditor" class="hk-card" hidden><h2 id="hkEditorTitle">New record</h2><div id="hkForm" class="hk-form"></div><div class="hk-form-actions"><button type="button" class="hk-button hk-button-muted" id="hkReset">Clear</button><button type="button" class="hk-button" id="hkSave">Save</button></div></section>
  <section class="hk-card"><div class="hk-table-heading"><div><h2 id="hkTableTitle">Records</h2><p id="hkTableHint"></p></div><button type="button" class="hk-button" id="hkNew" onclick="return window.hkOpenNewRecord(event);">New record</button></div><div id="hkTableLoading" class="hk-table-loading" role="status" aria-live="polite" hidden><span class="hk-table-spinner" aria-hidden="true"></span><span>Loading existing records</span></div><div class="table-responsive"><table id="hkTable" class="table table-striped table-hover hk-table"><thead></thead><tbody></tbody></table></div></section>
  <div id="hkChartGrid" class="hk-chart-grid"></div>
</div>

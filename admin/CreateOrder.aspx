<%@ Page Title="New order" Language="vb" AutoEventWireup="false" MasterPageFile="~/admin/Admin.Master" CodeBehind="CreateOrder.aspx.vb" Inherits="IndiaBobbles.CreateOrder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .co-items table { width: 100%; border-collapse: collapse; }
        .co-items th { font-size: .78rem; text-transform: uppercase; letter-spacing: .03em; color: #6b5f72; font-weight: 700; padding: 6px 6px; border-bottom: 2px solid #f1edf3; }
        .co-items td { padding: 8px 6px; border-bottom: 1px solid #f1edf3; vertical-align: middle; }
        .co-items .img { width: 44px; height: 44px; border-radius: 8px; background: #f6f4f8; display: flex; align-items: center; justify-content: center; overflow: hidden; }
        .co-items .img img { max-width: 100%; max-height: 100%; object-fit: contain; }
        .co-items .qty { width: 80px; }
        .co-items .price { width: 110px; }
        .co-items .amt { font-weight: 800; white-space: nowrap; text-align: right; min-width: 90px; }
        .co-items .rm { border: 0; background: none; color: #b4232f; font-size: 1.1rem; }
        .co-items .custom-name { margin-top: 6px; }
        .co-empty { color: #b4a6bd; font-style: italic; padding: 14px 6px; }
        .co-sum { font-size: .95rem; }
        .co-sum .r { display: flex; justify-content: space-between; align-items: center; padding: 5px 0; gap: 10px; }
        .co-sum .r input { width: 110px; text-align: right; }
        .co-sum .tot { border-top: 1px dashed #ddd5e2; margin-top: 6px; padding-top: 10px; font-size: 1.25rem; font-weight: 800; color: #330B3F; }
        .co-seg { display: flex; gap: 8px; flex-wrap: wrap; }
        .co-seg label { border: 1px solid #ddd5e2; border-radius: 20px; padding: 6px 14px; font-weight: 700; font-size: .88rem; color: #330B3F; cursor: pointer; background: #fff; }
        .co-seg input { display: none; }
        .co-seg input:checked + label { background: #330B3F; color: #ffc107; border-color: #330B3F; }
        .req { color: #b4232f; }
        .co-hint { font-size: .8rem; color: #6b5f72; margin-top: 3px; }
        .co-err { background: #fdecee; color: #b4232f; border-radius: 10px; padding: 10px 14px; margin-bottom: 14px; font-weight: 600; }
        .co-err ul { margin: 4px 0 0; padding-left: 18px; font-weight: 400; }
        .co-actions { position: sticky; bottom: 0; background: #fff; border-top: 1px solid #ece6ef; padding: 12px 0; margin-top: 6px; display: flex; gap: 10px; justify-content: flex-end; flex-wrap: wrap; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Body" runat="server">

    <div class="adm-head">
        <div>
            <h1>New order</h1>
            <p>Record a sale made on WhatsApp, by phone or in the store.</p>
        </div>
        <div><a href="orders.aspx" class="btn btn-ib-o btn-sm"><i class="fa fa-arrow-left"></i> Back to orders</a></div>
    </div>

    <asp:Literal ID="ErrorLiteral" runat="server" EnableViewState="false" />

    <asp:HiddenField ID="ItemsHidden" runat="server" ClientIDMode="Static" />

    <div class="row g-3">
        <!-- ============ Left ============ -->
        <div class="col-xl-8">

            <!-- Items -->
            <div class="adm-panel">
                <h2><i class="fa fa-cube"></i> Items <span class="req">*</span></h2>
                <div class="d-flex gap-2 flex-wrap mb-2">
                    <select id="coProduct" class="form-select" style="max-width:420px;" aria-label="Product">
                        <option value="">Choose a product…</option>
                    </select>
                    <button type="button" class="btn btn-ib btn-sm" id="coAdd"><i class="fa fa-plus"></i> Add</button>
                    <button type="button" class="btn btn-ib-o btn-sm" id="coAddCustom"><i class="fa fa-pencil"></i> Custom item</button>
                </div>
                <div class="co-hint mb-2">Prices start at the website sale price. Change them if you agreed a different price with the buyer.</div>
                <div class="co-items">
                    <table>
                        <thead><tr><th></th><th>Item</th><th>Qty</th><th>Price (₹)</th><th style="text-align:right;">Amount</th><th></th></tr></thead>
                        <tbody id="coRows"></tbody>
                    </table>
                    <div id="coEmpty" class="co-empty">No items yet. Pick a product above.</div>
                </div>
            </div>

            <!-- Buyer -->
            <div class="adm-panel">
                <h2><i class="fa fa-user"></i> Buyer</h2>
                <div class="row g-3">
                    <div class="col-md-6">
                        <label class="form-label">Name <span class="req">*</span></label>
                        <asp:TextBox ID="NameTextBox" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label">Bought via</label>
                        <asp:DropDownList ID="SourceDropDown" runat="server" CssClass="form-select">
                            <asp:ListItem Text="WhatsApp" Value="WhatsApp" />
                            <asp:ListItem Text="In store" Value="In store" />
                            <asp:ListItem Text="Phone call" Value="Phone call" />
                            <asp:ListItem Text="Instagram" Value="Instagram" />
                            <asp:ListItem Text="Facebook" Value="Facebook" />
                            <asp:ListItem Text="Exhibition / event" Value="Exhibition" />
                            <asp:ListItem Text="Other" Value="Other" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-6">
                        <label class="form-label">Mobile</label>
                        <asp:TextBox ID="PhoneTextBox" runat="server" CssClass="form-control" MaxLength="20" TextMode="Phone" placeholder="10-digit mobile" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label">Email</label>
                        <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" MaxLength="200" TextMode="Email" />
                        <div class="co-hint">Needed to email the receipt. If it matches a member, the order is linked to them.</div>
                    </div>
                </div>
                <div class="co-hint mt-2">Enter a mobile number or an email (or both).</div>
            </div>

            <!-- Delivery -->
            <div class="adm-panel">
                <h2><i class="fa fa-truck"></i> Delivery</h2>
                <div class="co-seg mb-3">
                    <asp:RadioButton ID="ShipRadio" runat="server" GroupName="delivery" Checked="true" ClientIDMode="Static" />
                    <label for="ShipRadio"><i class="fa fa-truck"></i> Ship to buyer</label>
                    <asp:RadioButton ID="StoreRadio" runat="server" GroupName="delivery" ClientIDMode="Static" />
                    <label for="StoreRadio"><i class="fa fa-shopping-bag"></i> Handed over in store</label>
                </div>

                <div id="coShipBox">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Receiver name</label>
                            <asp:TextBox ID="ShipNameTextBox" runat="server" CssClass="form-control" MaxLength="100" placeholder="Same as buyer if left empty" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Receiver mobile</label>
                            <asp:TextBox ID="ShipPhoneTextBox" runat="server" CssClass="form-control" MaxLength="20" TextMode="Phone" placeholder="Same as buyer if left empty" />
                        </div>
                        <div class="col-12">
                            <label class="form-label">Address <span class="req">*</span></label>
                            <asp:TextBox ID="AddressTextBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="House / flat, street, area, landmark" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">City <span class="req">*</span></label>
                            <asp:TextBox ID="CityTextBox" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-md-5">
                            <label class="form-label">State <span class="req">*</span></label>
                            <asp:DropDownList ID="StateDropDown" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-3">
                            <label class="form-label">Pincode <span class="req">*</span></label>
                            <asp:TextBox ID="PincodeTextBox" runat="server" CssClass="form-control" MaxLength="6" placeholder="6 digits" />
                        </div>
                    </div>

                    <div class="form-check mt-3">
                        <asp:CheckBox ID="SameBillingCheckBox" runat="server" Checked="true" ClientIDMode="Static" CssClass="" />
                        <label for="SameBillingCheckBox" class="form-check-label">Billing address is the same</label>
                    </div>
                </div>

                <div id="coBillBox" class="row g-3 mt-1">
                    <div class="col-12"><div class="co-hint" id="coBillHint">Billing address (optional for store sales)</div></div>
                    <div class="col-12">
                        <label class="form-label">Billing address</label>
                        <asp:TextBox ID="BillAddressTextBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" />
                    </div>
                    <div class="col-md-4">
                        <label class="form-label">City</label>
                        <asp:TextBox ID="BillCityTextBox" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-5">
                        <label class="form-label">State</label>
                        <asp:DropDownList ID="BillStateDropDown" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label">Pincode</label>
                        <asp:TextBox ID="BillPincodeTextBox" runat="server" CssClass="form-control" MaxLength="6" />
                    </div>
                </div>
            </div>
        </div>

        <!-- ============ Right ============ -->
        <div class="col-xl-4">

            <!-- Payment -->
            <div class="adm-panel">
                <h2><i class="fa fa-credit-card"></i> Payment</h2>
                <div class="mb-3">
                    <label class="form-label">Paid by</label>
                    <asp:DropDownList ID="PaymentModeDropDown" runat="server" CssClass="form-select" ClientIDMode="Static">
                        <asp:ListItem Text="UPI" Value="UPI" />
                        <asp:ListItem Text="Cash" Value="Cash" />
                        <asp:ListItem Text="Bank transfer" Value="Bank transfer" />
                        <asp:ListItem Text="Card (POS / link)" Value="Card" />
                        <asp:ListItem Text="Cash on delivery" Value="COD" />
                        <asp:ListItem Text="Not paid yet" Value="Unpaid" />
                    </asp:DropDownList>
                </div>
                <div class="mb-3" id="coRefBox">
                    <label class="form-label">Payment reference</label>
                    <asp:TextBox ID="TxnTextBox" runat="server" CssClass="form-control" MaxLength="100" placeholder="UPI / bank reference number" />
                </div>
                <div class="mb-3" id="coPaidOnBox">
                    <label class="form-label">Paid on</label>
                    <asp:TextBox ID="PaidOnTextBox" runat="server" CssClass="form-control" TextMode="Date" />
                </div>
                <div class="mb-1">
                    <label class="form-label">Order status</label>
                    <asp:DropDownList ID="StatusDropDown" runat="server" CssClass="form-select" ClientIDMode="Static">
                        <asp:ListItem Text="Paid – to ship" Value="3" />
                        <asp:ListItem Text="Cash on delivery – to ship" Value="4" />
                        <asp:ListItem Text="Processing (waiting for payment)" Value="2" />
                        <asp:ListItem Text="Shipped" Value="5" />
                        <asp:ListItem Text="Complete" Value="6" />
                    </asp:DropDownList>
                    <div class="co-hint">Set for you from the payment and delivery. Change it if needed.</div>
                </div>
            </div>

            <!-- Totals -->
            <div class="adm-panel">
                <h2><i class="fa fa-inr"></i> Total</h2>
                <div class="co-sum">
                    <div class="r"><span>Subtotal</span><span id="coSubtotal">₹0</span></div>
                    <div class="r"><span>Discount (₹)</span><asp:TextBox ID="DiscountTextBox" runat="server" CssClass="form-control form-control-sm" Text="0" ClientIDMode="Static" inputmode="decimal" /></div>
                    <div class="r"><span>Shipping (₹)</span><asp:TextBox ID="ShippingTextBox" runat="server" CssClass="form-control form-control-sm" Text="0" ClientIDMode="Static" inputmode="decimal" /></div>
                    <div class="r" id="coCodRow"><span>COD charge (₹)</span><asp:TextBox ID="CodTextBox" runat="server" CssClass="form-control form-control-sm" Text="0" ClientIDMode="Static" inputmode="decimal" /></div>
                    <div class="r tot"><span>Total</span><span id="coTotal">₹0</span></div>
                </div>
            </div>

            <!-- Notes -->
            <div class="adm-panel">
                <h2><i class="fa fa-sticky-note-o"></i> Notes</h2>
                <asp:TextBox ID="NotesTextBox" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" placeholder="Shipping notes, gift message, anything to remember" />
                <div class="form-check mt-3">
                    <asp:CheckBox ID="SendReceiptCheckBox" runat="server" Checked="true" ClientIDMode="Static" />
                    <label for="SendReceiptCheckBox" class="form-check-label">Email the receipt to the buyer</label>
                </div>
            </div>
        </div>
    </div>

    <div class="co-actions">
        <a href="orders.aspx" class="btn btn-ib-o">Cancel</a>
        <asp:Button ID="SaveButton" runat="server" Text="Create order" CssClass="btn btn-ib" ClientIDMode="Static" OnClientClick="return ibCreateOrderSubmit();" />
    </div>

    <script>
        (function () {
            var products = <%= ProductsJson %>;
            var byId = {};
            products.forEach(function (p) { byId[p.id] = p; });
            var rows = [];
            try { rows = JSON.parse(document.getElementById('ItemsHidden').value || '[]') || []; } catch (e) { rows = []; }

            var inr = new Intl.NumberFormat('en-IN', { maximumFractionDigits: 2 });
            function money(n) { return '₹' + inr.format(n || 0); }
            function num(v) { var n = parseFloat(String(v || '').replace(/[^0-9.\-]/g, '')); return isNaN(n) ? 0 : n; }
            function esc(s) { return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]; }); }

            // Product picker
            var sel = document.getElementById('coProduct');
            products.forEach(function (p) {
                var o = document.createElement('option');
                o.value = p.id;
                o.textContent = p.name + ' – ₹' + inr.format(p.price) + (p.out ? ' (out of stock)' : '');
                sel.appendChild(o);
            });

            function save() { document.getElementById('ItemsHidden').value = JSON.stringify(rows); }

            function render() {
                var tb = document.getElementById('coRows');
                tb.innerHTML = '';
                rows.forEach(function (r, i) {
                    var p = r.pid ? byId[r.pid] : null;
                    var img = p && p.img ? '<img src="' + esc(p.img) + '" alt="" />' : '<i class="fa fa-' + (r.pid ? 'image' : 'pencil') + ' text-muted"></i>';
                    var nameCell = r.pid
                        ? '<div class="fw-bold">' + esc(p ? p.name : r.name) + '</div><div class="co-hint">' + esc(p ? p.code : '') + '</div>'
                        : '<input type="text" class="form-control form-control-sm" data-f="name" data-i="' + i + '" maxlength="150" placeholder="Item name, e.g. Custom couple bobblehead" value="' + esc(r.name) + '" />';
                    var tr = document.createElement('tr');
                    tr.innerHTML =
                        '<td><div class="img">' + img + '</div></td>' +
                        '<td>' + nameCell + '</td>' +
                        '<td><input type="number" min="1" max="999" class="form-control form-control-sm qty" data-f="qty" data-i="' + i + '" value="' + r.qty + '" /></td>' +
                        '<td><input type="number" min="0" step="0.01" class="form-control form-control-sm price" data-f="price" data-i="' + i + '" value="' + r.price + '" /></td>' +
                        '<td class="amt">' + money(r.qty * r.price) + '</td>' +
                        '<td><button type="button" class="rm" data-rm="' + i + '" title="Remove"><i class="fa fa-times-circle"></i></button></td>';
                    tb.appendChild(tr);
                });
                document.getElementById('coEmpty').style.display = rows.length ? 'none' : '';
                save();
                totals();
            }

            function totals() {
                var sub = rows.reduce(function (s, r) { return s + r.qty * r.price; }, 0);
                var disc = Math.min(Math.max(num(document.getElementById('DiscountTextBox').value), 0), sub);
                var ship = Math.max(num(document.getElementById('ShippingTextBox').value), 0);
                var cod = isCod() ? Math.max(num(document.getElementById('CodTextBox').value), 0) : 0;
                document.getElementById('coSubtotal').textContent = money(sub);
                document.getElementById('coTotal').textContent = money(sub - disc + ship + cod);
            }

            document.getElementById('coAdd').addEventListener('click', function () {
                var p = byId[sel.value];
                if (!p) { sel.focus(); return; }
                var existing = rows.filter(function (r) { return r.pid === p.id; })[0];
                if (existing) existing.qty += 1;
                else rows.push({ pid: p.id, name: p.name, qty: 1, price: p.price });
                sel.value = '';
                render();
            });
            document.getElementById('coAddCustom').addEventListener('click', function () {
                rows.push({ pid: 0, name: '', qty: 1, price: 0 });
                render();
                var inputs = document.querySelectorAll('#coRows input[data-f="name"]');
                if (inputs.length) inputs[inputs.length - 1].focus();
            });
            document.getElementById('coRows').addEventListener('input', function (e) {
                var t = e.target, i = t.getAttribute('data-i'), f = t.getAttribute('data-f');
                if (i === null || !rows[i]) return;
                if (f === 'name') rows[i].name = t.value;
                if (f === 'qty') rows[i].qty = Math.max(1, Math.min(999, Math.round(num(t.value)) || 1));
                if (f === 'price') rows[i].price = Math.max(0, num(t.value));
                var amt = t.closest('tr').querySelector('.amt');
                if (amt) amt.textContent = money(rows[i].qty * rows[i].price);
                save();
                totals();
            });
            document.getElementById('coRows').addEventListener('click', function (e) {
                var b = e.target.closest('[data-rm]');
                if (!b) return;
                rows.splice(parseInt(b.getAttribute('data-rm'), 10), 1);
                render();
            });
            ['DiscountTextBox', 'ShippingTextBox', 'CodTextBox'].forEach(function (id) {
                document.getElementById(id).addEventListener('input', totals);
            });

            // Delivery + payment drive what is shown and the suggested status
            var mode = document.getElementById('PaymentModeDropDown');
            var status = document.getElementById('StatusDropDown');
            var statusTouched = false;
            status.addEventListener('change', function () { statusTouched = true; });
            function isCod() { return mode.value === 'COD'; }
            function inStore() { return document.getElementById('StoreRadio').checked; }

            function sync() {
                var store = inStore(), cod = isCod(), unpaid = mode.value === 'Unpaid';
                document.getElementById('coShipBox').style.display = store ? 'none' : '';
                var same = document.getElementById('SameBillingCheckBox').checked;
                document.getElementById('coBillBox').style.display = (store || !same) ? '' : 'none';
                document.getElementById('coBillHint').style.display = store ? '' : 'none';
                document.getElementById('coCodRow').style.display = cod ? '' : 'none';
                document.getElementById('coRefBox').style.display = (cod || unpaid || mode.value === 'Cash') ? 'none' : '';
                document.getElementById('coPaidOnBox').style.display = (cod || unpaid) ? 'none' : '';
                if (store && cod) mode.value = 'Cash';
                if (!statusTouched) {
                    status.value = unpaid ? '2' : store ? '6' : cod ? '4' : '3';
                }
                var codBox = document.getElementById('CodTextBox');
                if (cod && num(codBox.value) === 0 && !codBox.dataset.touched) codBox.value = '<%= DefaultCodFee %>';
                totals();
            }
            document.getElementById('CodTextBox').addEventListener('input', function () { this.dataset.touched = '1'; });
            ['ShipRadio', 'StoreRadio', 'SameBillingCheckBox', 'PaymentModeDropDown'].forEach(function (id) {
                document.getElementById(id).addEventListener('change', sync);
            });

            window.ibCreateOrderSubmit = function () {
                save();
                if (!rows.length) { alert('Add at least one item.'); return false; }
                for (var i = 0; i < rows.length; i++) {
                    if (!rows[i].pid && !String(rows[i].name || '').trim()) { alert('Give the custom item a name.'); return false; }
                }
                var btn = document.getElementById('SaveButton');
                setTimeout(function () { btn.disabled = true; btn.value = 'Saving…'; }, 0);
                return true;
            };

            render();
            sync();
        })();
    </script>
</asp:Content>

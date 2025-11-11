angular.module('Invoicing').directive('ledger', function ($http) {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'  // callback after save
        },
        templateUrl: '/Components/Html/LedgerModel.html',
        controller: function ($scope) {

            // Initialize all master data arrays
            $scope.ShippingLineList = [];
            $scope.PartyList = [];
            $scope.AgencyList = [];
            $scope.DeclareList = [];
            $scope.OfficeExpenseList = [];
            $scope.currencyTypes = [];

            $scope.currentLedger = {};
            $scope.isEditing = false;
            $scope.selectedItem = null;
            $scope.selectedStage = null;
            $scope.convertionRateInputDisabled = false;

            // Load all master data
            function loadMasterData() {
                $http.get('/Master/GetShippingLines').then(res => $scope.ShippingLineList = res.data || []);
                $http.get('/Master/GetParties').then(res => $scope.PartyList = res.data || []);
                $http.get('/Master/GetAgencies').then(res => $scope.AgencyList = res.data || []);
                $http.get('/Master/GetDeclares').then(res => $scope.DeclareList = res.data || []);
                $http.get('/Master/GetOfficeExpenses').then(res => $scope.OfficeExpenseList = res.data || []);
                $http.get('/Master/GetCurrencyMasters').then(res => {
                    $scope.currencyTypes = Array.isArray(res.data) ? res.data : [];
                });
            }

            loadMasterData();

            // Open modal
            $scope.openLedgerModal = function (item = null, operation) {
                $scope.isEditing = operation;
                $scope.currentLedger = operation ? angular.copy(item) : { status: true, date: new Date(), currencyId: 1, jobId: item.jobId };

                const date = item?.date ? new Date(item.date) : null;
                if (date instanceof Date) {
                    const year = date.getFullYear();
                    const month = String(date.getMonth() + 1).padStart(2, '0');
                    const day = String(date.getDate()).padStart(2, '0');
                    item.date = new Date(`${year}-${month}-${day}`);
                }

                if ($scope.currentLedger.date && typeof $scope.currentLedger.date === 'string') {
                    $scope.currentLedger.date = new Date($scope.currentLedger.date);
                }

                // Reset selected dropdown
                $scope.selectedItem = '';
                $scope.selectedStage = null;

                if (item) {
                    if (item.shippingLineId) {
                        $scope.selectedItem = 'S-' + item.shippingLineId;
                        $scope.selectedStage = 'ShippingLine';
                    } else if (item.partyId) {
                        $scope.selectedItem = 'P-' + item.partyId;
                        $scope.selectedStage = 'Party';
                    } else if (item.agencyId) {
                        $scope.selectedItem = 'A-' + item.agencyId;
                        $scope.selectedStage = 'Agency';
                    } else if (item.declareId) {
                        $scope.selectedItem = 'D-' + item.declareId;
                        $scope.selectedStage = 'Declare';
                    } else if (item.officeExpenseId) {
                        $scope.selectedItem = 'O-' + item.officeExpenseId;
                        $scope.selectedStage = 'Office Expense';
                    }
                }

                $scope.CurrencyChange($scope.currentLedger.currencyId);
                $('#LedgerDetailsModal').modal('show');
            };

            // Dropdown selection change
            $scope.onSelectChange = function (value) {
                $scope.currentLedger.shippingLineId = null;
                $scope.currentLedger.partyId = null;
                $scope.currentLedger.agencyId = null;
                $scope.currentLedger.declareId = null;
                $scope.currentLedger.officeExpenseId = null;
                $scope.selectedStage = null;

                if (!value) return;

                const [prefix, idStr] = value.split('-');
                const id = parseInt(idStr);

                switch (prefix) {
                    case 'S': $scope.currentLedger.shippingLineId = id; $scope.selectedStage = 'Shipping Line'; break;
                    case 'P': $scope.currentLedger.partyId = id; $scope.selectedStage = 'Party'; break;
                    case 'A': $scope.currentLedger.agencyId = id; $scope.selectedStage = 'Agency'; break;
                    case 'D': $scope.currentLedger.declareId = id; $scope.selectedStage = 'Declare'; break;
                    case 'O': $scope.currentLedger.officeExpenseId = id; $scope.selectedStage = 'Office Expense'; break;
                }
            };

            // Currency change
            $scope.CurrencyChange = function (currencyId) {
                const currency = $scope.currencyTypes.find(c => c.id === currencyId)?.code || '';
                if (currency === 'USD') {
                    $scope.currentLedger.convertionRate = 1;
                    $scope.convertionRateInputDisabled = true;
                } else {
                    $scope.convertionRateInputDisabled = false;
                }
            };

            // Save ledger
            $scope.LedgerSave = function () {
                const url = $scope.isEditing
                    ? '/Process/UpdateLedger'
                    : '/Process/CreateLedger';

                $http.post(url, $scope.currentLedger).then(function (res) {
                    if (res.data.success) {
                        toastr.success(res.data.message);
                        $('#LedgerDetailsModal').modal('hide');
                        $scope.onSuccess(); // call parent function to refresh list
                    } else {
                        toastr.error(res.data.message || 'Error while saving ledger');
                    }
                }, function () {
                    toastr.error('Server error while saving ledger');
                });
            };
        },
        link: function (scope, element, attrs) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data, operation) {
                    scope.openLedgerModal(data, operation);
                };
            }
        }
    };
});

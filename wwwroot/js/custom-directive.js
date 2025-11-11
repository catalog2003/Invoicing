
angular.module('Invoicing')

    // Define 'positive' directive
    .directive('positive', function () {
        return {
            restrict: 'A',
            require: 'ngModel',
            link: function (scope, elem, attrs, ngModel) {
                ngModel.$validators.positive = function (modelValue, viewValue) {
                    return modelValue == undefined || modelValue > 0;
                };
            }
        };
    })

    .filter('startFrom', function () {
        return function (input, start) {
            if (!input || !input.length) return [];
            start = +start; // parse to int
            return input.slice(start);
        };
    })
    .directive('sorting', function () {
        return {
            restrict: 'A', // Attribute-based directive
            scope: {
                list: '=',    // The list to be sorted (two-way binding)
                columnName: '@',  // The column to be sorted
                defaultOrder: '@' // Default sorting order ('asc' or 'desc')
            },
            link: function (scope, element) {
                let ascending = scope.defaultOrder === 'asc'; // Set default sorting order

                element.on('click', function () {
                    if (scope.list && scope.columnName) {
                        // Perform sorting
                        if (!scope.$root.$$phase) {
                            scope.$apply(function () {
                                scope.list.sort((a, b) => {
                                    const valA = a[scope.columnName];
                                    const valB = b[scope.columnName];

                                    // Handle null values
                                    if (valA === null && valB === null) return 0;
                                    if (valA === null) return 1; // Push null to the end
                                    if (valB === null) return -1; // Push null to the end

                                    // Handle number values
                                    if (typeof valA === 'number' && typeof valB === 'number') {
                                        return ascending ? valA - valB : valB - valA;
                                    }

                                    // Handle string values
                                    if (typeof valA === 'string' && typeof valB === 'string') {
                                        if (valA.toLowerCase() < valB.toLowerCase()) return ascending ? -1 : 1;
                                        if (valA.toLowerCase() > valB.toLowerCase()) return ascending ? 1 : -1;
                                        return 0;
                                    }

                                    // Handle mixed types (string and number) - prioritize number over string
                                    if (typeof valA === 'number' && typeof valB === 'string') return ascending ? -1 : 1;
                                    if (typeof valA === 'string' && typeof valB === 'number') return ascending ? 1 : -1;

                                    return 0; // In case of other mixed types or unexpected values
                                });
                            });
                        }



                        // Toggle sorting order for next click
                        ascending = !ascending;

                        // Update icon based on sorting order
                        const iconElement = element.find('i');
                        if (iconElement.length) {
                            iconElement
                                .removeClass(ascending ? 'fa fa-sort-down' : 'fa fa-sort-up')
                                .addClass(ascending ? 'fa fa-sort-up' : 'fa fa-sort-down');
                        } else {
                            console.error('Icon element not found within sorting directive.');
                        }
                    } else {
                        console.error('dataList or columnName is not defined.');
                    }
                });

                // Initial sorting based on default order
                if (scope.list && scope.columnName) {

                    if (!scope.$root.$$phase) {
                        scope.$apply(function () {
                            scope.list.sort((a, b) => {
                                const valA = a[scope.columnName];
                                const valB = b[scope.columnName];

                                if (valA === null && valB === null) return 0;
                                if (valA === null) return 1; // Push null to the end
                                if (valB === null) return -1; // Push null to the end

                                if (valA.toLowerCase() < valB.toLowerCase()) return ascending ? -1 : 1;
                                if (valA.toLowerCase() > valB.toLowerCase()) return ascending ? 1 : -1;
                                return 0;
                            });
                        });
                    }
                }
            },
        };
    })







    // Define 'contactNo' directive
    .directive('contactNo', function () {
        return {
            restrict: 'A',
            require: 'ngModel',
            link: function (scope, elem, attrs, ngModel) {
                ngModel.$validators.contactNo = function (modelValue) {
                    var value = modelValue;

                    // Regex to allow only digits and ensure exactly 10 digits
                    var regex = /^[0-9]{10}$/;

                    if (value == null || value == undefined) {
                        return true;
                    } else if (regex.test(value)) {
                        return true;
                    } else {
                        return false;
                    }
                };
            }
        };
    })

    // Define 'dynamicFilter' filter
    .filter('dynamicFilter', function () {
        return function (inputArray, searchQuery, columnNames) {
            if (!searchQuery || !columnNames || columnNames.length === 0) {
                return inputArray;
            }

            return inputArray.filter(function (item) {
                // Iterate over the specified column names to match the search query
                return columnNames.some(function (column) {
                    if (item[column]) {
                        return item[column].toString().toLowerCase().includes(searchQuery.toLowerCase());
                    }
                    return false;
                });
            });
        };
    })

    //excel export
    .directive('excelExport', function () {
        return {
            restrict: 'A',  // Attribute-based directive
            scope: {
                tableId: '@',    // The ID of the table to export
                fileName: '@',   // The name of the exported Excel file
                sheetName: '@',  // The name of the sheet inside the Excel file
                fileType: '@'    // File type (e.g., 'xlsx')
            },
            link: function (scope, element) {
                element.on('click', function () {
                    var tableId = scope.tableId || 'table';  // Default table ID
                    var fileName = scope.fileName || 'export';
                    var sheetName = scope.sheetName || 'Sheet1';
                    var fileType = scope.fileType || 'xlsx';

                    var tableElement = document.getElementById(tableId);
                    if (tableElement) {
                        var excelFile = XLSX.utils.table_to_book(tableElement, { sheet: sheetName });
                        XLSX.writeFile(excelFile, fileName + '.' + fileType);
                    } else {
                        console.error('Table element not found: ' + tableId);
                    }
                });
            }
        };
    })

    //Validating File Inputs takes file-model parameter
    .directive('fileModel', ['$parse', function ($parse) {
        return {
            restrict: 'A',
            require: 'ngModel',
            link: function (scope, element, attrs, ngModelCtrl) {
                var model = $parse(attrs.fileModel);
                var modelSetter = model.assign;

                element.bind('change', function () {
                    scope.$apply(function () {
                        var file = element[0].files[0];
                        modelSetter(scope, file);
                        // Set validity dynamically for the field
                        ngModelCtrl.$setValidity('required', !!file);
                    });
                });
            }
        };
    }])

    //searchable-dropdown
    .directive('searchableDropdown', function () {
        return {
            restrict: 'E',
            scope: {
                ddData: '=',
                ddModel: '=',
                ddLabel: '@',
                ddChange: '&?',
                ddDisabled: '<?'
            },
            template: `
                  <style>
                    .bootstrap-dropdown {
                      position: relative;
                      width: 100%;
                    }

                     .bootstrap-dropdown .dropdown-toggle {
                      display: block;
                      width: 100%;
                      padding: 0.375rem 0.75rem;
                      font-size: 1rem;
                      line-height: 1.5;
                      color: #495057;
                      background-color: #fff;
                      background-clip: padding-box;
                      border: 1px solid #ced4da;
                      border-radius: 0.375rem;
                      transition: border-color .15s ease-in-out, box-shadow .15s ease-in-out;
                      cursor: pointer;
                      appearance: none;
                      background-image: none !important;
                      background-repeat: no-repeat;
                      background-position: right 0.75rem center;
                      overflow-x: auto;
                      overflow-y: hidden;
                      white-space: normal;
                      word-break: break-word;
                      scrollbar-width: none;
                    }
                    .bootstrap-dropdown .dropdown-toggle::-webkit-scrollbar {
                      display: none; /* Chrome, Safari, Edge */
                    }

                    .bootstrap-dropdown .dropdown-toggle:focus {
                      border-color: #86b7fe;
                      outline: 0;
                      box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.25);
                    }

                    .bootstrap-dropdown .dropdown-menu {
                      position: absolute;
                      z-index: 1000;
                      display: block;
                      width: 100%;
                      background-color: #fff;
                      border: 1px solid rgba(0,0,0,.15);
                      border-radius: 0.375rem;
                      box-shadow: 0 0.5rem 1rem rgba(0,0,0,.175);
                      margin-top: 0.125rem;
                      padding: 0;
                      height: 250px;
                      overflow-y: scroll;
                    }

                    .bootstrap-dropdown .dropdown-search {
                      width: 100%;
                      padding: 0.375rem 0.75rem;
                      border: none;
                      border-bottom: 1px solid #ced4da;
                      box-sizing: border-box;
                    }

                    .bootstrap-dropdown .dropdown-item {
                      padding: 0.375rem 0.75rem;
                      cursor: pointer;
                      white-space: normal;
                      word-break: break-word;
                    }

                    .bootstrap-dropdown .dropdown-item:hover {
                      background-color: #f8f9fa;
                    }

                    .bootstrap-dropdown .dropdown-toggle.disabled {
                      pointer-events: none;
                      background-color: #e9ecef;
                      opacity: 0.65;
                      cursor: not-allowed;
                    }
                    .dropdown-toggle::after {
                        display: inline-block;
                        margin-left: 0.5em;
                        content: "";
                        border: 2px solid;
                        block-size: 0.55em;
                        border-block-start: 0;
                        border-inline-start: 0;
                        inline-size: 0.55em;
                        margin-block-start: -0.297em;
                        margin-inline: 0.8em 0;
                        transform: rotate(45deg);
                        float: inline-end;
                        margin-top: 2%;
                    }
                  </style>
                  <div class="bootstrap-dropdown" ng-click="toggleDropdown($event)">
                    <div class="dropdown-toggle form-control" ng-class="{ 'disabled': ddDisabled }">
                      {{ getSelectedLabel() || '-- Select --' }}
                    </div>
                    <div class="dropdown-menu" ng-show="dropdownOpen">
                      <input type="text"
                             class="dropdown-search"
                             placeholder="Search..."
                             ng-model="searchText"
                             ng-click="$event.stopPropagation()" />
                      <div class="dropdown-item"
                           ng-click="selectItem(null); $event.stopPropagation()">
                        -- Select --
                      </div>
                      <div class="dropdown-item"
                           ng-repeat="item in ddData | filter:searchText"
                           ng-click="selectItem(item); $event.stopPropagation()">
                        {{ item[ddLabel] }}
                      </div>
                    </div>
                  </div>
                `,
            controller: function ($scope, $document, $timeout) {
                $scope.dropdownOpen = false;
                $scope.searchText = '';

                $scope.toggleDropdown = function ($event) {
                    if ($scope.ddDisabled) return;
                    $scope.dropdownOpen = !$scope.dropdownOpen;
                    $event.stopPropagation();
                };

                $scope.selectItem = function (item) {
                    $scope.ddModel = item ? item.name : null;
                    $scope.dropdownOpen = false;
                    $scope.searchText = '';

                    if ($scope.ddChange) {
                        $timeout(function () {
                            $scope.ddChange();
                        });
                    }
                };

                $scope.getSelectedLabel = function () {
                    const selected = $scope.ddData?.find(x => x.name === $scope.ddModel);
                    return selected ? selected[$scope.ddLabel] : '';
                };

                $document.on('click', function () {
                    $scope.$apply(() => {
                        $scope.dropdownOpen = false;
                    });
                });

                $scope.$on('$destroy', function () {
                    $document.off('click');
                });
            }
        };
    });


formatToDDMMYYYY = function (dateObj1) {
    var dateObj = new Date(dateObj1);
    const day = ("0" + dateObj.getDate()).slice(-2);
    const month = ("0" + (dateObj.getMonth() + 1)).slice(-2);
    const year = dateObj.getFullYear();
    return `${day}/${month}/${year}`;
};
formatToDDMMYYYYhhmm = function (dateObj1) {
    var dateObj = new Date(dateObj1);

    const day = ("0" + dateObj.getDate()).slice(-2);
    const month = ("0" + (dateObj.getMonth() + 1)).slice(-2);
    const year = dateObj.getFullYear();

    let hours = dateObj.getHours();
    let minutes = ("0" + dateObj.getMinutes()).slice(-2);
    const ampm = hours >= 12 ? 'PM' : 'AM';

    hours = hours % 12;
    hours = hours ? hours : 12; // the hour '0' should be '12'

    return `${day}/${month}/${year} ${hours}:${minutes} ${ampm}`;
};

parseDDMMYYYY = function (dateStr) {
    if (dateStr) {
        const [day, month, year] = dateStr.split('/');
        return new Date(year, month - 1, day, 5, 30); // month is 0-based
    }
    return null;
}

function parseDDMMYYYYhhmm(dateTimeStr) {
    if (dateTimeStr) {
        const [datePart, timeStr, ampm] = dateTimeStr.split(' ');
        const [day, month, year] = datePart.split('/').map(Number);
        const [hourStr, minuteStr] = timeStr.split(':');

        let hour = parseInt(hourStr);
        const minute = parseInt(minuteStr);

        if (ampm === 'PM' && hour !== 12) hour += 12;
        if (ampm === 'AM' && hour === 12) hour = 0;

        return new Date(year, month - 1, day, hour, minute);
    }
    return null;
}

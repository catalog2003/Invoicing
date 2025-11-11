angular.module('Invoicing').directive('commodity', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/CommodityModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openCommodityModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentCommodity = model ? angular.copy(model) : {};
                $('#CommodityDetailsModal').modal('show');
            };

            // Save
            $scope.CommoditySave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateCommodity/' + $scope.currentCommodity.id
                    : '/Master/CreateCommodity';

                $http.post(url, $scope.currentCommodity).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Commodity Added');
                        $scope.onSuccess();
                        $('#CommodityDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add commodity');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openCommodityModal(data);
                };
            }
        }
    };
});
